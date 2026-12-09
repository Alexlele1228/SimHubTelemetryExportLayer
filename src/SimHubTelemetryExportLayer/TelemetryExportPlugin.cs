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
        // Customer class
        private PluginSettings _settings = new PluginSettings();
        public ImageSource PictureIcon => null;

        public PluginManager PluginManager { get; set; }

        // lifecycle register properties & actions, load settings
        // runs once at startup
        public void Init(PluginManager pluginManager)
        {
            _settings = this.ReadCommonSettings<PluginSettings>(SettingsKey, () => new PluginSettings());

            this.AttachDelegate("HasTelemetry", () => _logic.GetSnapshot().HasTelemetry);
            this.AttachDelegate("SpeedKmh", () => _logic.GetSnapshot().SpeedKmh);
            this.AttachDelegate("PeakSpeedKmh", () => _logic.GetSnapshot().PeakSpeedKmh);
            this.AddAction("ResetPeakSpeed", (action, args) => _logic.ResetPeakSpeed());

            Logging.Current.Info("MyPlugin - Settings loaded successfully.");
            Logging.Current.Warn("MyPlugin - Unexpected null value for property X.");
            //Logging.Current.Error("MyPlugin - Failed to parse data file: " + ex.Message);
        }

        // lifecycle called every frame with fresh GameData up to 60Hz
        // runs every frame (~60 times per second) — keep it fast
        public void DataUpdate(PluginManager pluginManager, ref GameData data)
        {
            if (data.GameRunning && data.OldData != null && data.NewData != null)
            {
                double speedKmh = data.NewData.SpeedKmh;
                double rpms = data.NewData.Rpms; // Engine RPM
                double maxRpm = data.NewData.MaxRpm; // Engine redline RPM
                string gear = data.NewData.Gear; // Current gear ("N", "R", "1"–"8")
                double throttle = data.NewData.Throttle; // 0.0 – 1.0
                double brake = data.NewData.Brake;        // 0.0 – 1.0
                double clutch = data.NewData.Clutch;       // 0.0 – 1.0
                double steering = data.NewData.Steering;
                string carModel = data.NewData.CarModel;
                string trackName = data.NewData.TrackName;
                int currentLap = data.NewData.CurrentLap;
                bool isInPit = data.NewData.IsInPit;
                bool isInMenu = data.NewData.IsInMenu;
                string sessionType = data.NewData.SessionType; // Race/Qualify/Practice etc.
                double fuelLevel = data.NewData.FuelLevel;
                double fuelPercent = data.NewData.FuelPercent;


                double[] tyreTemperature = data.NewData.TyreTemperature; // Tyre temps (FL, FR, RL, RR)
                double[] tyrePressure = data.NewData.TyrePressure; // Tyre pressures (FL, FR, RL, RR)
                double[] brakeTemperature = data.NewData.BrakeTemperature; // Brake temps (FL, FR, RL, RR)

                string gameName = data.GameName;
            }

            // 1. Detect car/session change
            // if (data.OldData.CarModel != data.NewData.CarModel)
            // {
            //     // Car has changed — reset computed values
            // }

            // // Detect gear change
            // if (data.OldData.Gear != data.NewData.Gear)
            // {
            //     // Gear shifted
            // }

            // 2. Access raw game data which not exposed by normalized layer
            // var rawValue = pluginManager.GetPropertyValue("DataCorePlugin.GameRawData.Physics.WheelAngularSpeed01");
            // if (rawValue != null)
            // {
            //     float angularSpeed = (float)rawValue;
            // }

            if(_settings.Enabled) {
                _logic.Update(speedKmh);
            }
        }

        // lifecycle save settings, clean up resources
        // runs once on shutdown or game switch
        public void End(PluginManager pluginManager)
        {
            _logic.Update(null);
            this.SaveCommonSettings(SettingsKey, _settings);
            Logging.Current.Info("MyPlugin - Shutting down");
        }

        // UI
        public Control GetWPFSettingsControl(PluginManager pluginManager)
        {
            var enabled = new CheckBox
            {
                Content = "Enable telemetry demo",
                Margin = new Thickness(16)
            };
            enabled.SetBinding(CheckBox.IsCheckedProperty, new Binding(nameof(PluginSettings.Enabled))
            {
                Source = _settings,
                Mode = BindingMode.TwoWay
            });

            return new UserControl { Content = enabled };
        }
    }
}
