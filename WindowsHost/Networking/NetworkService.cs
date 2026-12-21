using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace PhoneVR.WindowsHost.Networking
{
    /// <summary>
    /// Network service for the Windows host.
    /// Listens for phone connections over USB (via USB tethering IP)
    /// or Wi-Fi on the local network.
    /// </summary>
    public class NetworkService
    {
        private TcpListener _listener;
        private TcpClient _client;
        private NetworkStream _stream;
        private Thread _receiveThread;
        private bool _isRunning = false;
        private bool _isConnected = false;
        private string _connectedDeviceId = "";
        private CancellationTokenSource _cts;

        [Serializable]
        public class ConnectionInfo
        {
            public bool IsConnected;
            public string ConnectionType; // "USB" or "Wi-Fi"
            public string RemoteIP;
            public float RTT;
            public float PacketLoss;
        }

        public ConnectionInfo CurrentConnection { get; } = new ConnectionInfo();

        public event Action<byte[]> OnDataReceived;
        public event Action OnConnected;
        public event Action OnDisconnected;

        public async Task InitializeAsync()
        {
            _cts = new CancellationTokenSource();
            _isRunning = true;

            // Listen on port 8889 for incoming phone connections
            _listener = new TcpListener(IPAddress.Any, 8889);
            _listener.Start();

            // Start accepting connections
            _ = AcceptConnectionsAsync(_cts.Token);

            Console.WriteLine("[NETWORK] Network service initialized. Listening on port 8889");
        }

        private async Task AcceptConnectionsAsync(CancellationToken token)
        {
            while (_isRunning && !token.IsCancellationRequested)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    var remoteEP = client.Client.RemoteEndPoint as IPEndPoint;
                    var remoteIP = remoteEP?.Address.ToString() ?? "unknown";

                    Console.WriteLine($"[NETWORK] Connection from {remoteIP}");

                    if (_client != null)
                    {
                        // Reject - only one phone at a time
                        client.Close();
                        continue;
                    }

                    _client = client;
                    _stream = client.GetStream();
                    _isConnected = true;
                    _connectedDeviceId = $"Phone_{remoteIP}";

                    CurrentConnection.IsConnected = true;
                    CurrentConnection.RemoteIP = remoteIP;
                    CurrentConnection.ConnectionType = IsUSBConnection(remoteIP) ? "USB" : "Wi-Fi";

                    OnConnected?.Invoke();

                    // Start receive thread
                    _receiveThread = new Thread(ReceiveLoop);
                    _receiveThread.IsBackground = true;
                    _receiveThread.Start();
                }
                catch (ObjectDisposedException) { break; }
                catch (Exception ex)
                {
                    Console.WriteLine($"[NETWORK] Accept error: {ex.Message}");
                }
            }
        }

        private bool IsUSBConnection(string ip)
        {
            // USB tethering typically uses link-local or specific subnet
            // This is a heuristic - actual detection depends on OS configuration
            return ip.StartsWith("169.254.") || ip.StartsWith("192.168.");
        }

        private void ReceiveLoop()
        {
            try
            {
                byte[] buffer = new byte[4096];
                while (_isConnected && _client.Connected)
                {
                    int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        byte[] received = new byte[bytesRead];
                        Array.Copy(buffer, received, bytesRead);

                        // Invoke on main thread equivalent
                        OnDataReceived?.Invoke(received);
                    }
                    else
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[NETWORK] Receive error: {ex.Message}");
            }

            _isConnected = false;
            OnDisconnected?.Invoke();
        }

        public void Update()
        {
            // Update connection health metrics
            // RTT, packet loss measurement would go here
        }

        public bool Send(byte[] data, bool reliable = true)
        {
            if (!_isConnected || _stream == null) return false;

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

            _cts?.Cancel();

            _receiveThread?.Interrupt();
            _stream?.Close();
            _client?.Close();
            _listener?.Stop();

            Console.WriteLine("[NETWORK] Network service shut down");
        }
    }
}
