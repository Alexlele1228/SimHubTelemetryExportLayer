# SimHubTelemetryExportLayer

一个基于 .NET Framework 4.8 的 SimHub 插件起点。示例从 SimHub 读取标准化车速，计算峰值并发布仪表盘属性。设置、遥测接入和部署已接好，项目可以作为遥测导出插件的基础。

## 从业务逻辑开始

- [TelemetryLogic.cs](src/SimHubTelemetryExportLayer/TelemetryLogic.cs) 的 `Update` 是业务入口。每次收到遥测时传入车速，收到 `null` 时结束当前连续采样。
- [TelemetryExportPlugin.cs](src/SimHubTelemetryExportLayer/TelemetryExportPlugin.cs) 在 `DataUpdate` 读取 `data.NewData`，把最新一帧保存在 `LatestTelemetry`。游戏停止、没有新帧或关闭开关时，该属性为 `null`。
- [TelemetryFrame.cs](src/SimHubTelemetryExportLayer/TelemetryFrame.cs) 对应 [GameData_properties.txt](GameData_properties.txt) 的 333 个属性。常规数值保留 SimHub 的原始类型和单位，坐标数组会复制。对手列表、圈速历史等由 SimHub 管理的对象应在回调内同步读取。跨线程导出需要先复制所需数据。
- [PluginSettings.cs](src/SimHubTelemetryExportLayer/PluginSettings.cs) 定义持久化配置。示例设置在插件结束时保存。

`DataUpdate` 每来一帧就唤醒后台任务，WebSocket 推送随 SimHub 实际提供的帧率变化。例如 SimHub 每秒提供 60 帧时，跟得上的客户端可以每秒收到约 60 条消息。发送跟不上时只保留最新帧，遥测回调无需等待网络。

## 局域网客户端连接

插件监听宿主机的网络接口。SimHub 的 **Telemetry Export** 设置页可以填固定的 TCP 端口，默认 `0` 由系统选择空闲端口。修改后重启 SimHub，设置页和日志会显示实际端口。

客户端在 `local.` 浏览 mDNS 服务 `_simhub-tel._tcp`。解析服务实例后，用 SRV 记录的主机和端口，加上 TXT 的 `path` 拼出 WebSocket 地址。TXT 包含 `scheme=ws`、`path=/telemetry`、`version=1`。

```sh
dns-sd -B _simhub-tel._tcp local.
dns-sd -L "<实例名>" _simhub-tel._tcp local.
```

也可以用实际局域网 IP 直连，例如 `ws://192.168.1.20:53124/telemetry`。在 Windows 防火墙上允许 SimHub 通过专用网络接受入站连接。这个端点使用明文 WebSocket，无身份验证，供可信局域网客户端使用。

每条 WebSocket 文本消息是一个 JSON 对象，格式为 `{"type":"telemetry","data":{…}}`。数据字段沿用 `TelemetryFrame` 的名称，发送数值、字符串、时间、枚举和已复制的坐标。SDK 管理的对手列表、圈速历史及其他复合对象保留在回调内使用。遥测停止或关闭开关时，发送 `{"type":"telemetry","data":null}`。

在插件设置页填写 **Last-frame JSON file** 可选路径后，遥测结束时把最后一帧有效数据写为同格式的 JSON 快照。每次写入会覆盖这个文件。

## 在 macOS 或 Windows 运行离线示例

安装 .NET 10 SDK 后，从仓库根目录执行以下命令。`dotnet --list-sdks` 应列出一个 `10.0.x` SDK。Apple Silicon Mac 请选择 macOS Arm64 SDK。[微软 .NET 10 下载页](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```sh
dotnet run --project demo/TelemetryDemo
```

控制台使用与插件相同的 `TelemetryLogic.cs`。输入 `0 → 120 → 80` km/h 后，峰值应为 `120`。重置后峰值变为当前车速 `80`，断开后可用状态变为 `False`，两个车速值归零。

在 macOS 上用 VS Code 写业务逻辑时，用较新的 Microsoft C# 扩展，打开 `demo/TelemetryDemo` 文件夹。这个文件夹配置了由 C# 扩展直接加载项目，可以从 `Program.cs` 跳转到被项目引用的 `TelemetryLogic.cs`。根目录的解决方案用于 Windows 插件开发，需要 SimHub 安装目录里的 DLL。

如果 VS Code 报 `The SDK 'Microsoft.NET.Sdk' specified could not be found`，在 VS Code 的终端里运行 `dotnet --list-sdks`。安装 SDK 后完全退出并重新打开 VS Code，使扩展重新检测 SDK。

## 在 Windows 编译并部署

安装 SimHub 和 .NET Framework 4.8 Developer Pack。首次配置时，把仓库根目录的 `.env.example` 复制为 `.env`，将 `SIMHUB_DIR` 设置为 `SimHubWPF.exe` 所在目录，例如 `SIMHUB_DIR=D:\SimHub`。路径里可以有空格，无需加引号。Visual Studio 和命令行构建都读取这个文件，修改后重新加载 Visual Studio 项目即可。

用 Visual Studio 2022 的“.NET 桌面开发”工作负载打开解决方案，选择 **Release** 后生成，也可以用 .NET SDK 在 PowerShell 执行下列命令。

```powershell
dotnet build .\SimHubTelemetryExportLayer.sln -c Release
```

关闭 SimHub 后，用下面的命令编译并把插件 DLL 和调试符号复制到 `.env` 中配置的安装目录。

```powershell
dotnet build .\SimHubTelemetryExportLayer.sln -c Debug -p:DeployToSimHub=true
```

手动部署时，将 `src\SimHubTelemetryExportLayer\bin\Release\net48` 下的 `SimHubTelemetryExportLayer.dll` 和 `Fleck.dll` 一起复制到 SimHub 安装目录。

## 在 SimHub 验证

1. 启动 SimHub，在 **Settings → Plugins** 中启用 **Telemetry Export Layer**。左侧的 **Telemetry Export** 页提供 `Enable telemetry` 开关和 WebSocket 端口设置。
2. 启动支持的游戏，在 **Available properties** 搜索 `TelemetryExportPlugin`。停车时，`HasTelemetry` 为真且 `SpeedKmh` 可以为零。开始行驶后，`PeakSpeedKmh` 记录连续采样期间的最高车速。
3. 在 **Controls and events** 绑定 `TelemetryExportPlugin.ResetPeakSpeed`。降速后触发动作，峰值应回到当前车速。停止游戏或关闭 Demo 开关后，下次遥测回调会清空属性。

需要调试时，用 Debug 配置部署，然后在 Visual Studio 中附加到 `SimHubWPF.exe`，在 `TelemetryLogic.Update` 中设置断点。

参考 [SimHub 官方插件 SDK](https://github.com/SHWotever/SimHub/wiki/Plugin-and-extensions-SDKs)。随 SimHub 安装的完整示例位于 `PluginSdk\User.PluginSdkDemo`。
