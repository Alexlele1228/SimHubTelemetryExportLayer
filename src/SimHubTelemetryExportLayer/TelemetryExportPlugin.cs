using System;
using System.Threading;
using GameReaderCommon;
using SimHub.Plugins;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using SimHub;

namespace SimHubTelemetryExportLayer
{
    [PluginName("Telemetry Export Layer")]
    [PluginDescription("Demo for processing normalized SimHub telemetry.")]
    [PluginAuthor("Alex Wong")]
    // IPlugin: Required. Lifecycle methods + metadata attributes
    // IDataPlugin: Provides DataUpdate() called every frame
    // IWPFSettingsV2: Provides a settings UI panel inside SimHub
    public sealed class TelemetryExportPlugin : IPlugin, IDataPlugin, IWPFSettingsV2
    {
        private const string SettingsKey = "GeneralSettings";
        public string LeftMenuTitle => "Telemetry Export";

        // Customer class
        private readonly TelemetryLogic _logic = new TelemetryLogic();
        // exporter
        private readonly TelemetryExporter _exporter = new TelemetryExporter();
        // Customer class
        private PluginSettings _settings = new PluginSettings();
        private TelemetryFrame _latestTelemetry;

        public TelemetryFrame LatestTelemetry => Volatile.Read(ref _latestTelemetry);
        public ImageSource PictureIcon => null;

        public PluginManager PluginManager { get; set; }

        // lifecycle register properties & actions, load settings
        // runs once at startup
        public void Init(PluginManager pluginManager)
        {
            _settings = this.ReadCommonSettings<PluginSettings>(SettingsKey, () => new PluginSettings());
            try
            {
                _exporter.InitWebSocket(_settings.WebSocketPort);
                Logging.Current.Info($"Telemetry Export - Listening on TCP {_exporter.ListeningPort}.");
            }
            catch (Exception ex)
            {
                Logging.Current.Error($"Telemetry Export - Could not start the WebSocket listener on port {_settings.WebSocketPort}.", ex);
            }

            this.AttachDelegate("HasTelemetry", () => _logic.GetSnapshot().HasTelemetry);
            this.AttachDelegate("SpeedKmh", () => _logic.GetSnapshot().SpeedKmh);
            this.AttachDelegate("PeakSpeedKmh", () => _logic.GetSnapshot().PeakSpeedKmh);
            this.AddAction("ResetPeakSpeed", (action, args) => _logic.ResetPeakSpeed());
        }

        public void DataUpdate(PluginManager pluginManager, ref GameData data)
        {
            var newData = data.NewData;
            var frame = _settings.Enabled && data.GameRunning && newData != null
                ? new TelemetryFrame(newData)
                : null;

            _logic.Update(frame?.SpeedKmh);
            _exporter.ExportToWebSocket(frame);
            var previousFrame = Interlocked.Exchange(ref _latestTelemetry, frame);
            if (frame == null)
            {
                _exporter.QueueSnapshotExport(_settings.SnapshotFilePath, previousFrame);
            }
        }

        // lifecycle save settings, clean up resources
        // runs once on shutdown or game switch
        public void End(PluginManager pluginManager)
        {
            var lastFrame = Interlocked.Exchange(ref _latestTelemetry, null);
            _exporter.DestroyWebSocket();
            _logic.Update(null);
            _exporter.QueueSnapshotExport(_settings.SnapshotFilePath, lastFrame);
            _exporter.FlushSnapshotExports();
            this.SaveCommonSettings(SettingsKey, _settings);
            Logging.Current.Info("MyPlugin - Shutting down");
        }

        // UI
        public Control GetWPFSettingsControl(PluginManager pluginManager)
        {
            var enabled = new CheckBox { Content = "Enable telemetry" };
            enabled.SetBinding(CheckBox.IsCheckedProperty, new Binding(nameof(PluginSettings.Enabled))
            {
                Source = _settings,
                Mode = BindingMode.TwoWay
            });

            var port = new TextBox { Width = 100, HorizontalAlignment = HorizontalAlignment.Left };
            port.SetBinding(TextBox.TextProperty, new Binding(nameof(PluginSettings.WebSocketPort))
            {
                Source = _settings,
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                ValidatesOnExceptions = true
            });

            var panel = new StackPanel { Margin = new Thickness(16) };
            panel.Children.Add(enabled);
            panel.Children.Add(new TextBlock
            {
                Text = "WebSocket port (0 = automatic, restart SimHub to apply)",
                Margin = new Thickness(0, 12, 0, 4)
            });
            panel.Children.Add(port);
            panel.Children.Add(new TextBlock
            {
                Text = _exporter.ListeningPort > 0
                    ? $"Listening on TCP {_exporter.ListeningPort}"
                    : "WebSocket listener is stopped"
            });
            panel.Children.Add(new TextBlock
            {
                Text = "Last-frame JSON file (optional, overwritten when telemetry stops)",
                Margin = new Thickness(0, 12, 0, 4)
            });
            var snapshotFile = new TextBox();
            snapshotFile.SetBinding(TextBox.TextProperty, new Binding(nameof(PluginSettings.SnapshotFilePath))
            {
                Source = _settings,
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
            panel.Children.Add(snapshotFile);
            return new UserControl { Content = panel };
        }
    }
}
