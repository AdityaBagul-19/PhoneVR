using System;
using System.Threading;
using System.Threading.Tasks;

using PhoneVR.WindowsHost.Media;
using PhoneVR.WindowsHost.Networking;
using PhoneVR.WindowsHost.Panels;
using PhoneVR.WindowsHost.VirtualEnvironment;

namespace PhoneVR.WindowsHost.Host
{
    /// <summary>
    /// Main entry point for the PhoneVR Windows Host application.
    /// Provides dashboard, connection management, media services,
    /// and panel management for the paired Android phone.
    /// </summary>
    internal static class Program
    {
        private static async Task Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   PhoneVR Windows Host v1.0.0");
            Console.WriteLine("========================================");
            Console.WriteLine();

            Console.WriteLine("[INFO] Hardware constraints:");
            Console.WriteLine("  - Laptop camera: PROHIBITED");
            Console.WriteLine("  - Phone rear camera: only camera source");
            Console.WriteLine("  - Phone owns immediate head tracking");
            Console.WriteLine();

            var host = new PhoneVRHost();

            try
            {
                await host.InitializeAsync();
                await host.RunAsync();
            }
            catch (OperationCanceledException)
            {
                // Normal Ctrl+C path.
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FATAL] Host application error: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                Environment.ExitCode = 1;
            }

            Console.WriteLine("PhoneVR Host shutting down...");
        }
    }

    /// <summary>
    /// The PhoneVR Windows host service.
    /// Manages connections, media, panels, and virtual environment.
    ///
    /// The host is an OPTIONAL accelerator: it never drives head tracking and
    /// the phone keeps rendering if this process is not running.
    /// </summary>
    public class PhoneVRHost
    {
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();

        private NetworkService? _networkService;
        private MediaEngine? _mediaEngine;
        private PanelManager? _panelManager;
        private VirtualEnvironmentService? _virtualEnvironment;
        private HostDashboard? _dashboard;

        private bool _isRunning;

        public async Task InitializeAsync()
        {
            Console.WriteLine("[INIT] Initializing PhoneVR Host...");

            _networkService = new NetworkService();
            _mediaEngine = new MediaEngine();
            _panelManager = new PanelManager();
            _virtualEnvironment = new VirtualEnvironmentService();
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

            try
            {
                while (_isRunning && !_cts.Token.IsCancellationRequested)
                {
                    _dashboard?.Update();
                    _networkService?.Update();
                    _mediaEngine?.Update();
                    _panelManager?.Update();

                    await Task.Delay(16, _cts.Token); // ~60 Hz loop
                }
            }
            catch (OperationCanceledException)
            {
                // Expected on shutdown.
            }

            await ShutdownAsync();
        }

        public Task ShutdownAsync()
        {
            Console.WriteLine("[SHUTDOWN] Shutting down PhoneVR Host...");

            _networkService?.Shutdown();
            _mediaEngine?.Shutdown();
            _panelManager?.Shutdown();
            _virtualEnvironment?.Shutdown();
            _cts.Cancel();
            _cts.Dispose();

            _isRunning = false;
            Console.WriteLine("[SHUTDOWN] PhoneVR Host stopped");
            return Task.CompletedTask;
        }

        public NetworkService? GetNetworkService() => _networkService;
        public MediaEngine? GetMediaEngine() => _mediaEngine;
        public PanelManager? GetPanelManager() => _panelManager;
        public VirtualEnvironmentService? GetVirtualEnvironment() => _virtualEnvironment;
    }
}
