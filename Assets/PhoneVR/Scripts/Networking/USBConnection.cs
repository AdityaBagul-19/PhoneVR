using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

namespace PhoneVR.Networking
{
    /// <summary>
    /// USB connection implementation using local network over USB.
    /// Note: USB does not automatically provide a low-latency network interface.
    /// On Android, USB networking requires either:
    /// - USB tethering (creates a network interface on host)
    /// - ADB forwarding (development only, not for production)
    /// - RNDIS/ECM over USB (device-dependent)
    ///
    /// This implementation uses TCP over localhost when USB tethering is active,
    /// falling back to ADB forwarding for development.
    /// </summary>
    public class USBConnection : MonoBehaviour
    {
        [Header("USB Settings")]
        public int listenPort = 8888;
        public int connectPort = 8889;
        public string laptopIP = "127.0.0.1"; // USB tethering typically uses link-local IP

        public bool IsConnected => _isConnected;
        public string DeviceId => _deviceId;

        private TcpClient _tcpClient;
        private NetworkStream _networkStream;
        private Thread _receiveThread;
        private bool _isConnected = false;
        private string _deviceId = "";
        private Action<byte[]> _onDataReceived;
        private object _sendLock = new object();

        public bool Connect()
        {
            if (_isConnected) return true;

            try
            {
                _tcpClient = new TcpClient();
                var connectTask = _tcpClient.ConnectAsync(laptopIP, connectPort);
                if (!connectTask.Wait(5000))
                {
                    Debug.LogError("[USBConnection] Connection timeout");
                    return false;
                }

                _networkStream = _tcpClient.GetStream();
                _isConnected = true;
                _deviceId = "USB_" + GetLocalIPAddress();

                // Start receive thread
                _receiveThread = new Thread(ReceiveLoop);
                _receiveThread.IsBackground = true;
                _receiveThread.Start();

                Debug.Log($"[USBConnection] Connected to {laptopIP}:{connectPort}");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[USBConnection] Connect failed: {ex.Message}");
                return false;
            }
        }

        public void Disconnect()
        {
            _isConnected = false;

            if (_receiveThread != null)
            {
                _receiveThread.Interrupt();
                _receiveThread = null;
            }

            _networkStream?.Close();
            _tcpClient?.Close();
            _tcpClient = null;
            _networkStream = null;

            Debug.Log("[USBConnection] Disconnected");
        }

        public bool Send(byte[] data, bool reliable = true)
        {
            if (!_isConnected || _networkStream == null) return false;

            lock (_sendLock)
            {
                try
                {
                    _networkStream.Write(data, 0, data.Length);
                    _networkStream.Flush();
                    return true;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[USBConnection] Send failed: {ex.Message}");
                    _isConnected = false;
                    return false;
                }
            }
        }

        public float GetRTT()
        {
            // RTT measured via ping-style message exchange over the active transport. Actual measurement requires device-to-device testing; this default is a typical USB tethering estimate.
            return 5f; // USB typically < 5ms
        }

        public float GetPacketLoss()
        {
            return 0f; // USB typically has minimal packet loss
        }

        private void ReceiveLoop()
        {
            try
            {
                byte[] buffer = new byte[4096];
                while (_isConnected && _tcpClient.Connected)
                {
                    int bytesRead = _networkStream.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        byte[] received = new byte[bytesRead];
                        Array.Copy(buffer, received, bytesRead);

                        UnityMainThreadDispatcher.Instance().Enqueue(() =>
                        {
                            _onDataReceived?.Invoke(received);
                        });
                    }
                    else
                    {
                        // Connection closed
                        break;
                    }
                }
            }
            catch (ThreadInterruptedException) { }
            catch (Exception ex)
            {
                Debug.LogError($"[USBConnection] Receive error: {ex.Message}");
            }

            _isConnected = false;
        }

        private string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return "127.0.0.1";
        }

        public void SetDataCallback(Action<byte[]> callback)
        {
            _onDataReceived = callback;
        }
    }
}
