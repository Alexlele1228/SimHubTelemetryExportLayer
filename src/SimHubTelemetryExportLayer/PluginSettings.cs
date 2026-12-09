namespace SimHubTelemetryExportLayer
{
    public sealed class PluginSettings
    {
        private volatile bool _enabled = true;

        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }
    }
}
