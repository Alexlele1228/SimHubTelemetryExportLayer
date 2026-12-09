using System;

namespace SimHubTelemetryExportLayer
{
    internal sealed class TelemetryLogic
    {
        private readonly object _gate = new object();
        private TelemetrySnapshot _snapshot;

        // Called on every telemetry update. A null speed ends the current sample sequence.
        public void Update(double? speedKmh)
        {
            lock (_gate)
            {
                if (!speedKmh.HasValue || double.IsNaN(speedKmh.Value) || double.IsInfinity(speedKmh.Value))
                {
                    _snapshot = default;
                    return;
                }

                var speed = Math.Abs(speedKmh.Value);
                _snapshot = new TelemetrySnapshot(speed, Math.Max(speed, _snapshot.PeakSpeedKmh));
            }
        }

        public TelemetrySnapshot GetSnapshot()
        {
            lock (_gate)
            {
                return _snapshot;
            }
        }

        public void ResetPeakSpeed()
        {
            lock (_gate)
            {
                if (_snapshot.HasTelemetry)
                {
                    _snapshot = new TelemetrySnapshot(_snapshot.SpeedKmh, _snapshot.SpeedKmh);
                }
            }
        }
    }

    internal readonly struct TelemetrySnapshot
    {
        public TelemetrySnapshot(double speedKmh, double peakSpeedKmh)
        {
            HasTelemetry = true;
            SpeedKmh = speedKmh;
            PeakSpeedKmh = peakSpeedKmh;
        }

        public bool HasTelemetry { get; }
        public double SpeedKmh { get; }
        public double PeakSpeedKmh { get; }
    }
}
