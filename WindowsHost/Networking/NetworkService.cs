using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace PhoneVR.WindowsHost.Networking
{
    /// <summary>
    /// Network service for the Windows host.
    /// Listens for the phone connection over USB tethering or Wi-Fi LAN.
    ///
    /// RTT and packet loss are NOT measured yet; the corresponding fields stay
    /// at -1 ("unknown") until a heartbeat echo exists.
    /// </summary>
    public class NetworkService
    {
        private TcpListener? _listener;
        private TcpClient? _client;
        private NetworkStream? _stream;
        private Thread? _receiveThread;
        private CancellationTokenSource? _cts;

        private bool _isRunning;
        private bool _isConnected;
        private string _connectedDeviceId = string.Empty;

        [Serializable]
        public class ConnectionInfo
        {
            public bool IsConnected;
            public string ConnectionType = string.Empty; // "USB" or "Wi-Fi"
            public string RemoteIP = string.Empty;
            public float RTT = -1f;          // -1 = not measured
            public float PacketLoss = -1f;   // -1 = not measured
        }

        public ConnectionInfo CurrentConnection { get; } = new ConnectionInfo();

        public event Action<byte[]>? OnDataReceived;
        public event Action? OnConnected;
        public event Action? OnDisconnected;

        public Task InitializeAsync()
        {
            _cts = new CancellationTokenSource();
            _isRunning = true;

            // Listen on port 8889 for incoming phone connections.
            _listener = new TcpListener(IPAddress.Any, 8889);
            _listener.Start();

            _ = AcceptConnectionsAsync(_listener, _cts.Token);

            Console.WriteLine("[NETWORK] Network service initialized. Listening on port 8889");
            return Task.CompletedTask;
        }

        private async Task AcceptConnectionsAsync(TcpListener listener, CancellationToken token)
        {
            while (_isRunning && !token.IsCancellationRequested)
            {
                try
                {
                    var client = await listener.AcceptTcpClientAsync(token);
                    var remoteEP = client.Client.RemoteEndPoint as IPEndPoint;
                    var remoteIP = remoteEP?.Address.ToString() ?? "unknown";

                    Console.WriteLine($"[NETWORK] Connection from {remoteIP}");

                    if (_client != null)
                    {
                        // Only one phone at a time.
                        Console.WriteLine("[NETWORK] Already connected; rejecting second client.");
                        client.Close();
                        continue;
                    }

                    _client = client;
                    _stream = client.GetStream();
                    _isConnected = true;
                    _connectedDeviceId = $"Phone_{remoteIP}";

                    CurrentConnection.IsConnected = true;
                    CurrentConnection.RemoteIP = remoteIP;
                    CurrentConnection.ConnectionType = ClassifyConnection(remoteIP) ? "USB" : "Wi-Fi";

                    OnConnected?.Invoke();
                    StartReceiveThread(client);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[NETWORK] Accept error: {ex.Message}");
                }
            }
        }

        private void StartReceiveThread(TcpClient client)
        {
            _receiveThread = new Thread(() => ReceiveLoop(client))
            {
                IsBackground = true,
                Name = "PhoneVR.Receive"
            };
            _receiveThread.Start();
        }

        /// <summary>
        /// Heuristic only. Android USB tethering (RNDIS) hands out 192.168.42.x
        /// addresses; ordinary Wi-Fi LANs use other 192.168.x.x / 10.x ranges.
        /// The previous check classified ALL 192.168.* as USB, which mislabelled
        /// every Wi-Fi client. A real answer needs interface inspection, which is
        /// not implemented.
        /// </summary>
        private static bool IsLikelyUsbTether(string ip)
        {
            return ip.StartsWith("192.168.42.", StringComparison.Ordinal);
        }

        private static bool ClassifyConnection(string ip)
        {
            return IsLikelyUsbTether(ip);
        }

        private void ReceiveLoop(TcpClient client)
        {
            try
            {
                var stream = client.GetStream();
                byte[] buffer = new byte[4096];

                while (_isConnected && client.Connected)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead <= 0)
                    {
                        break;
                    }

                    byte[] received = new byte[bytesRead];
                    Array.Copy(buffer, received, bytesRead);

                    OnDataReceived?.Invoke(received);
                }
            }
            catch (Exception ex) when (ex is not ThreadInterruptedException)
            {
                Console.WriteLine($"[NETWORK] Receive error: {ex.Message}");
            }

            _isConnected = false;
            CurrentConnection.IsConnected = false;
            OnDisconnected?.Invoke();
        }

        public void Update()
        {
            // RTT / packet-loss sampling would live here once a heartbeat echo
            // is implemented. Left empty deliberately - reporting 0 would be fake.
        }

        public bool Send(byte[] data)
        {
            if (!_isConnected || _stream == null)
            {
                return false;
            }

            try
            {
                _stream.Write(data, 0, data.Length);
                _stream.Flush();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[NETWORK] Send error: {ex.Message}");
                _isConnected = false;
                return false;
            }
        }

        public bool IsConnected() => _isConnected;

        public string GetConnectedDeviceId() => _connectedDeviceId;

        public void Shutdown()
        {
            _isRunning = false;
            _isConnected = false;
            CurrentConnection.IsConnected = false;

            _cts?.Cancel();

            _receiveThread?.Interrupt();

            try { _stream?.Close(); } catch { /* already torn down */ }
            try { _client?.Close(); } catch { /* already torn down */ }
            try { _listener?.Stop(); } catch { /* already torn down */ }

            _stream = null;
            _client = null;
            _listener = null;
            _receiveThread = null;

            Console.WriteLine("[NETWORK] Network service shut down");
        }
    }
}
