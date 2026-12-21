using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace PhoneVR.WindowsHost.Host
{
    /// <summary>
    /// Main entry point for the PhoneVR Windows Host application.
    /// Provides dashboard, connection management, media services,
    /// and panel management for the paired Android phone.
    /// </summary>
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   PhoneVR Windows Host v1.0.0");
            Console.WriteLine("========================================");
            Console.WriteLine();

            // Validate hardware constraints
            Console.WriteLine("[INFO] Hardware constraints:");
            Console.WriteLine("  - Laptop camera: PROHIBITED");
            Console.WriteLine("  - Phone rear camera: Only camera source");
            Console.WriteLine("  - Phone owns immediate head tracking");
            Console.WriteLine();

            var host = new PhoneVRHost();

            try
            {
                await host.InitializeAsync();
                await host.RunAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FATAL] Host application error: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine("PhoneVR Host shutting down...");
        }
    }

    /// <summary>
    /// The PhoneVR Windows host service.
    /// Manages connections, media, panels, and virtual environment.
    /// </summary>
    public class PhoneVRHost
    {
        private NetworkService _networkService;
        private MediaEngine _mediaEngine;
        private PanelManager _panelManager;
        private VirtualEnvironment _virtualEnvironment;
        private HostDashboard _dashboard;

        private bool _isRunning = false;
        private CancellationTokenSource _cts;

        public async Task InitializeAsync()
        {
            Console.WriteLine("[INIT] Initializing PhoneVR Host...");

            _cts = new CancellationTokenSource();

            _networkService = new NetworkService();
            _mediaEngine = new MediaEngine();
            _panelManager = new PanelManager();
            _virtualEnvironment = new VirtualEnvironment();
            _dashboard = new HostDashboard(this);

            await _networkService.InitializeAsync();
            await _mediaEngine.InitializeAsync();
            await _panelManager.InitializeAsync();
            await _virtualEnvironment.InitializeAsync();

            Console.WriteLine("[INIT] PhoneVR Host initialized successfully");
        }

        public async Task RunAsync()
        {
            _isRunning = true;
            Console.WriteLine("[RUN] PhoneVR Host running. Press Ctrl+C to exit.");

            Console.CancelKeyPress += (s, e) =>
            {
                e.Cancel = true;
                _isRunning = false;
                _cts.Cancel();
            };

            while (_isRunning && !_cts.Token.IsCancellationRequested)
            {
                // Update dashboard
                _dashboard.Update();

                // Update network service
                _networkService.Update();

                // Update media engine
                _mediaEngine.Update();

                // Update panel manager
                _panelManager.Update();

                await Task.Delay(16, _cts.Token); // ~60 FPS
            }

            await ShutdownAsync();
        }

        public async Task ShutdownAsync()
        {
            Console.WriteLine("[SHUTDOWN] Shutting down PhoneVR Host...");

            _networkService?.Shutdown();
            _mediaEngine?.Shutdown();
            _panelManager?.Shutdown();
            _virtualEnvironment?.Shutdown();

            _isRunning = false;
            Console.WriteLine("[SHUTDOWN] PhoneVR Host stopped");
        }

        public NetworkService GetNetworkService() => _networkService;
        public MediaEngine GetMediaEngine() => _mediaEngine;
        public PanelManager GetPanelManager() => _panelManager;
        public VirtualEnvironment GetVirtualEnvironment() => _virtualEnvironment;
    }
}
