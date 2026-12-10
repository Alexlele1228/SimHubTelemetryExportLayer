using System;

namespace SimHubTelemetryExportLayer
{
    public sealed class PluginSettings
    {
        private volatile bool _enabled = true;
        private volatile string _snapshotFilePath;
        private int _webSocketPort;

        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }

        public int WebSocketPort
        {
            get => _webSocketPort;
            set
            {
                if (value < 0 || value > 65535)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Enter a port from 0 to 65535.");
                }
                _webSocketPort = value;
            }
        }

        public string SnapshotFilePath
        {
            get => _snapshotFilePath;
            set => _snapshotFilePath = value;
        }
    }
}
