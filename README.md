# SimHubTelemetryExportLayer

一个基于 .NET Framework 4.8 的 SimHub 插件起点。示例从 SimHub 读取标准化车速，计算峰值并发布仪表盘属性。设置、遥测接入和部署已接好，项目可以作为遥测导出插件的基础。

## 从业务逻辑开始

- [TelemetryLogic.cs](src/SimHubTelemetryExportLayer/TelemetryLogic.cs) 的 `Update` 是业务入口。每次收到遥测时传入车速，收到 `null` 时结束当前连续采样。
- [TelemetryExportPlugin.cs](src/SimHubTelemetryExportLayer/TelemetryExportPlugin.cs) 负责把 SimHub 数据映射给业务层，以及注册属性、动作和设置页。需要增加遥测字段时，在这里从 `data.NewData` 取值，并扩展业务输入。
- [PluginSettings.cs](src/SimHubTelemetryExportLayer/PluginSettings.cs) 定义持久化配置。示例设置在插件结束时保存。

`DataUpdate` 在遥测热路径上。添加 HTTP、UDP 或文件导出时，可在 `Init` 启动后台消费者，在数据回调中入队，并在 `End` 停止消费者。Demo 只在 SimHub 内发布数据。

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

也可以手动将 `src\SimHubTelemetryExportLayer\bin\Release\net48\SimHubTelemetryExportLayer.dll` 复制到 SimHub 安装目录。若目录写入受限，可用资源管理器完成复制。

## 在 SimHub 验证

1. 启动 SimHub，在 **Settings → Plugins** 中启用 **Telemetry Export Layer**。左侧的 **Telemetry Export** 页提供 `Enable telemetry demo` 开关。
2. 启动支持的游戏，在 **Available properties** 搜索 `TelemetryExportPlugin`。停车时，`HasTelemetry` 为真且 `SpeedKmh` 可以为零。开始行驶后，`PeakSpeedKmh` 记录连续采样期间的最高车速。
3. 在 **Controls and events** 绑定 `TelemetryExportPlugin.ResetPeakSpeed`。降速后触发动作，峰值应回到当前车速。停止游戏或关闭 Demo 开关后，下次遥测回调会清空属性。

需要调试时，用 Debug 配置部署，然后在 Visual Studio 中附加到 `SimHubWPF.exe`，在 `TelemetryLogic.Update` 中设置断点。

参考 [SimHub 官方插件 SDK](https://github.com/SHWotever/SimHub/wiki/Plugin-and-extensions-SDKs)。随 SimHub 安装的完整示例位于 `PluginSdk\User.PluginSdkDemo`。
