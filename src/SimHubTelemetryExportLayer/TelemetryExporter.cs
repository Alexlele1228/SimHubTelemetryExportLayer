using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using Fleck;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SimHub;

namespace SimHubTelemetryExportLayer
{
    public sealed class TelemetryExporter
    {
        internal const string WebSocketPath = "/telemetry";
        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            ContractResolver = new TelemetryContractResolver(),
            FloatFormatHandling = FloatFormatHandling.String
        };

        private readonly object _lifecycleGate = new object();
        private readonly object _fileGate = new object();
        private TelemetryServer _server;
        private TelemetryFrame _lastFrame;
        private Task _fileExport = Task.CompletedTask;

        public int ListeningPort => Volatile.Read(ref _server)?.Port ?? 0;

        public void ExportToFile(string filePath)
        {
            var frame = Volatile.Read(ref _lastFrame);
            if (frame == null)
            {
                throw new InvalidOperationException("No telemetry has been captured.");
            }

            WriteSnapshot(filePath, frame);
        }

        internal void QueueSnapshotExport(string filePath, TelemetryFrame frame)
        {
            if (frame == null || string.IsNullOrWhiteSpace(filePath))
            {
                return;
            }

            lock (_fileGate)
            {
                _fileExport = _fileExport.ContinueWith(_ =>
                {
                    try
                    {
                        WriteSnapshot(filePath, frame);
                    }
                    catch (Exception ex)
                    {
                        Logging.Current.Error("Telemetry Export - Could not save the telemetry snapshot.", ex);
                    }
                }, TaskScheduler.Default);
            }
        }

        internal void FlushSnapshotExports()
        {
            Task pending;
            lock (_fileGate)
            {
                pending = _fileExport;
            }
            if (!pending.Wait(TimeSpan.FromSeconds(2)))
            {
                Logging.Current.Warn("Telemetry Export - The snapshot write is still pending.");
            }
        }

        public void InitWebSocket(int port = 0)
        {
            if (port < 0 || port > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(port));
            }

            lock (_lifecycleGate)
            {
                if (_server == null)
                {
                    Volatile.Write(ref _server, new TelemetryServer(port));
                }
            }
        }

        public void ExportToWebSocket(TelemetryFrame frame)
        {
            if (frame != null)
            {
                Volatile.Write(ref _lastFrame, frame);
            }

            Volatile.Read(ref _server)?.Publish(frame);
        }

        public void DestroyWebSocket()
        {
            lock (_lifecycleGate)
            {
                Interlocked.Exchange(ref _server, null)?.Dispose();
            }
        }

        private static string Serialize(TelemetryFrame frame) =>
            JsonConvert.SerializeObject(new { type = "telemetry", data = frame }, JsonSettings);

        private static void WriteSnapshot(string filePath, TelemetryFrame frame)
        {
            var destination = Path.GetFullPath(filePath);
            var temporaryFile = Path.Combine(Path.GetDirectoryName(destination), Guid.NewGuid() + ".tmp");
            try
            {
                File.WriteAllText(temporaryFile, Serialize(frame));
                if (File.Exists(destination))
                {
                    File.Replace(temporaryFile, destination, null);
                }
                else
                {
                    File.Move(temporaryFile, destination);
                }
            }
            finally
            {
                if (File.Exists(temporaryFile))
                {
                    File.Delete(temporaryFile);
                }
            }
        }

        private sealed class TelemetryContractResolver : DefaultContractResolver
        {
            protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
            {
                var properties = base.CreateProperties(type, memberSerialization);
                if (type != typeof(TelemetryFrame))
                {
                    return properties;
                }

                // SDK-owned objects and lists may change while this worker is serializing.
                return properties.Where(property =>
                {
                    var valueType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                    return valueType.IsPrimitive || valueType.IsEnum || valueType == typeof(string)
                        || valueType == typeof(DateTime) || valueType == typeof(TimeSpan) || valueType == typeof(double[]);
                }).ToList();
            }
        }

        private sealed class TelemetryServer : IDisposable
        {
            private const int SendTimeoutMilliseconds = 2000;
            private readonly WebSocketServer _listener;
            private readonly ConcurrentDictionary<Guid, Client> _clients = new ConcurrentDictionary<Guid, Client>();
            private readonly CancellationTokenSource _stop = new CancellationTokenSource();
            private readonly CancellationToken _stopToken;
            private readonly object _broadcastGate = new object();
            private readonly SemaphoreSlim _broadcastReady = new SemaphoreSlim(0, 1);
            private readonly Task _workers;
            private TelemetryFrame _latestFrame;

            internal TelemetryServer(int port)
            {
                _stopToken = _stop.Token;
                bool windows = Environment.OSVersion.Platform == PlatformID.Win32NT;
                bool dualStack = windows && Socket.OSSupportsIPv6;
                var address = dualStack ? "[::]" : "0.0.0.0";
                _listener = new WebSocketServer($"ws://{address}:{port}", dualStack);
                try
                {
                    if (windows)
                    {
                        // Fleck's default listener enables SO_REUSEADDR.
                        var family = dualStack ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork;
                        var listenerSocket = new Socket(family, SocketType.Stream, ProtocolType.Tcp);
                        try
                        {
                            listenerSocket.ExclusiveAddressUse = true;
                            if (dualStack)
                            {
                                listenerSocket.DualMode = true;
                            }
                            _listener.ListenerSocket.Dispose();
                            _listener.ListenerSocket = new SocketWrapper(listenerSocket);
                        }
                        catch
                        {
                            listenerSocket.Dispose();
                            throw;
                        }
                    }
                    _listener.Start(ConfigureClient);
                    Port = _listener.Port;
                    var broadcast = Task.Run(BroadcastAsync);
                    _workers = windows ? Task.WhenAll(broadcast, Task.Run(AdvertiseAsync)) : broadcast;
                }
                catch
                {
                    _listener.Dispose();
                    _broadcastReady.Dispose();
                    _stop.Dispose();
                    throw;
                }
            }

            internal int Port { get; }

            internal void Publish(TelemetryFrame frame)
            {
                if (!ReferenceEquals(Interlocked.Exchange(ref _latestFrame, frame), frame))
                {
                    SignalBroadcast();
                }
            }

            private void SignalBroadcast()
            {
                lock (_broadcastGate)
                {
                    if (!_stopToken.IsCancellationRequested && _broadcastReady.CurrentCount == 0)
                    {
                        _broadcastReady.Release();
                    }
                }
            }

            private void ConfigureClient(IWebSocketConnection socket)
            {
                var id = socket.ConnectionInfo.Id;
                socket.OnClose = () => _clients.TryRemove(id, out _);
                socket.OnOpen = () =>
                {
                    if (!string.Equals(socket.ConnectionInfo.Path, WebSocketPath, StringComparison.Ordinal))
                    {
                        socket.Close((int)WebSocketCloseStatus.PolicyViolation);
                        return;
                    }

                    _clients[id] = new Client(socket);
                    if (_stopToken.IsCancellationRequested || !socket.IsAvailable)
                    {
                        _clients.TryRemove(id, out _);
                        Abort(socket);
                        return;
                    }

                    SignalBroadcast();
                };
            }

            private async Task BroadcastAsync()
            {
                var clock = Stopwatch.StartNew();
                TelemetryFrame serializedFrame = null;
                var message = Serialize(null);
                try
                {
                    int waitMilliseconds = Timeout.Infinite;
                    while (!_stopToken.IsCancellationRequested)
                    {
                        await _broadcastReady.WaitAsync(waitMilliseconds, _stopToken).ConfigureAwait(false);
                        long nextSendTimeout = long.MaxValue;

                        if (!_clients.IsEmpty)
                        {
                            var frame = Volatile.Read(ref _latestFrame);
                            if (!ReferenceEquals(frame, serializedFrame))
                            {
                                message = Serialize(frame);
                                serializedFrame = frame;
                            }

                            foreach (var entry in _clients)
                            {
                                var client = entry.Value;
                                long now = clock.ElapsedMilliseconds;
                                if (client.PendingSend != null && !client.PendingSend.IsCompleted)
                                {
                                    long expiresAt = client.SendStarted + SendTimeoutMilliseconds;
                                    if (now >= expiresAt)
                                    {
                                        _clients.TryRemove(entry.Key, out _);
                                        Abort(client.Socket);
                                    }
                                    else
                                    {
                                        nextSendTimeout = Math.Min(nextSendTimeout, expiresAt);
                                    }
                                    continue;
                                }

                                if (client.PendingSend != null && !client.PendingSend.Result)
                                {
                                    _clients.TryRemove(entry.Key, out _);
                                    Abort(client.Socket);
                                    continue;
                                }

                                if (!ReferenceEquals(client.LastMessage, message))
                                {
                                    client.LastMessage = message;
                                    client.SendStarted = now;
                                    Task<bool> send = SendAsync(client.Socket, message);
                                    client.PendingSend = send;
                                    if (!send.IsCompleted || !send.Result)
                                    {
                                        nextSendTimeout = Math.Min(nextSendTimeout, now + SendTimeoutMilliseconds);
                                        _ = send.ContinueWith(_ => SignalBroadcast(), CancellationToken.None,
                                            TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
                                    }
                                }
                            }
                        }

                        waitMilliseconds = nextSendTimeout == long.MaxValue
                            ? Timeout.Infinite
                            : (int)Math.Max(0, nextSendTimeout - clock.ElapsedMilliseconds);
                    }
                }
                catch (OperationCanceledException) when (_stopToken.IsCancellationRequested)
                {
                }
                catch (Exception ex)
                {
                    Logging.Current.Error("Telemetry Export - WebSocket broadcast stopped.", ex);
                }
            }

            private async Task AdvertiseAsync()
            {
                try
                {
                    _stopToken.ThrowIfCancellationRequested();
                    var registration = await MdnsRegistration.RegisterAsync(Port, WebSocketPath).ConfigureAwait(false);
                    try
                    {
                        await Task.Delay(Timeout.Infinite, _stopToken).ConfigureAwait(false);
                    }
                    finally
                    {
                        await registration.UnregisterAsync().ConfigureAwait(false);
                    }
                }
                catch (OperationCanceledException) when (_stopToken.IsCancellationRequested)
                {
                }
                catch (Exception ex)
                {
                    Logging.Current.Warn("Telemetry Export - mDNS reporting failed. Direct WebSocket connections remain available.", ex);
                }
            }

            private static async Task<bool> SendAsync(IWebSocketConnection socket, string message)
            {
                try
                {
                    await socket.Send(message).ConfigureAwait(false);
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }

            private static void Abort(IWebSocketConnection socket)
            {
                // A close frame can block behind a stalled write.
                if (socket is WebSocketConnection connection)
                {
                    connection.Socket.Dispose();
                }
            }

            public void Dispose()
            {
                _stop.Cancel();
                _listener.Dispose();
                foreach (var client in _clients.Values)
                {
                    Abort(client.Socket);
                }
                _clients.Clear();
                _ = _workers.ContinueWith(_ =>
                {
                    lock (_broadcastGate)
                    {
                        _broadcastReady.Dispose();
                    }
                    _stop.Dispose();
                }, TaskScheduler.Default);
            }

            private sealed class Client
            {
                internal Client(IWebSocketConnection socket) => Socket = socket;

                internal IWebSocketConnection Socket { get; }
                internal Task<bool> PendingSend { get; set; }
                internal long SendStarted { get; set; }
                internal string LastMessage { get; set; }
            }
        }
    }
}
