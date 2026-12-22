using System;
using System.IO;
using System.Threading.Tasks;

namespace PhoneVR.WindowsHost.Media
{
    /// <summary>
    /// Media engine for the Windows host.
    ///
    /// HONEST STATUS: video decoding is NOT implemented. This class currently
    /// validates paths and tracks playback intent; it does not decode a frame.
    ///
    /// The previous version hard-coded `HasNVENC = true; HasNVDEC = true;`
    /// inside a try/catch that could never throw, which reported hardware
    /// encoding as available when no encoder was ever used. Those flags are now
    /// false and are only set by real detection.
    /// </summary>
    public class MediaEngine
    {
        private bool _isInitialized;
        private int _activeVideoCount;

        private string? _loadedPath;
        private bool _isPlaying;
        private double _positionSeconds;

        /// <summary>True once <see cref="InitializeAsync"/> has completed.</summary>
        public bool UseHardwareDecoding { get; private set; }

        /// <summary>NVENC encoding is not implemented. Always false.</summary>
        public bool HasNVENC => false;

        /// <summary>NVDEC decoding is not implemented. Always false.</summary>
        public bool HasNVDEC => false;

        /// <summary>
        /// True when an NVIDIA driver is present on the machine. This is a
        /// capability probe only - it does not mean PhoneVR uses the GPU.
        /// </summary>
        public bool NvidiaDriverDetected { get; private set; }

        public bool IsInitialized() => _isInitialized;

        /// <summary>Number of videos currently loaded. Decoding is not implemented, so this is 0 or 1.</summary>
        public int ActiveVideoCount => _activeVideoCount;

        public Task InitializeAsync()
        {
            Console.WriteLine("[MEDIA] Initializing MediaEngine...");

            NvidiaDriverDetected = DetectNvidiaDriver();

            // No decoder is wired up yet, so hardware decoding cannot be claimed.
            UseHardwareDecoding = false;

            _isInitialized = true;

            Console.WriteLine($"[MEDIA] Initialized. Decoder: none (placeholder). " +
                              $"NVIDIA driver present: {NvidiaDriverDetected}. " +
                              $"NVENC: {HasNVENC}, NVDEC: {HasNVDEC}");
            return Task.CompletedTask;
        }

        /// <summary>
        /// Real filesystem probe for the NVIDIA driver. Used only to log what the
        /// machine has; it does not enable any code path.
        /// </summary>
        private static bool DetectNvidiaDriver()
        {
            string systemRoot = Environment.GetFolderPath(Environment.SpecialFolder.System);

            if (!string.IsNullOrEmpty(systemRoot))
            {
                string nvml = Path.Combine(systemRoot, "nvml.dll");
                if (File.Exists(nvml))
                {
                    return true;
                }
            }

            string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            if (!string.IsNullOrEmpty(programFiles))
            {
                string smi = Path.Combine(programFiles, "NVIDIA Corporation", "NVSMI", "nvidia-smi.exe");
                if (File.Exists(smi))
                {
                    return true;
                }
            }

            return false;
        }

        public bool LoadVideo(string videoPath, out string? error)
        {
            if (string.IsNullOrWhiteSpace(videoPath))
            {
                error = "Video path is empty.";
                return false;
            }

            if (!File.Exists(videoPath))
            {
                error = $"Video file not found: {videoPath}";
                return false;
            }

            // No decoder yet - record intent only.
            _loadedPath = videoPath;
            _positionSeconds = 0d;
            _isPlaying = false;
            _activeVideoCount = 1;
            error = null;

            Console.WriteLine($"[MEDIA] Video path accepted (no decoder attached): {videoPath}");
            return true;
        }

        public void Play()
        {
            if (_loadedPath == null)
            {
                Console.WriteLine("[MEDIA] Play ignored - no video loaded.");
                return;
            }

            _isPlaying = true;
            Console.WriteLine("[MEDIA] Play requested (decoder not implemented).");
        }

        public void Pause()
        {
            _isPlaying = false;
            Console.WriteLine("[MEDIA] Pause requested (decoder not implemented).");
        }

        public void Seek(double seconds)
        {
            _positionSeconds = Math.Max(0d, seconds);
            Console.WriteLine($"[MEDIA] Seek to {_positionSeconds:F2}s (decoder not implemented).");
        }

        public void SetVolume(float volume)
        {
            Console.WriteLine($"[MEDIA] Volume set to {Math.Clamp(volume, 0f, 1f):F2} (no audio pipeline yet).");
        }

        /// <summary>
        /// Returns the last requested position. Because nothing is decoding, this
        /// does not advance with wall-clock time - it is not a measured position.
        /// </summary>
        public double GetPlaybackPosition() => _positionSeconds;

        public bool IsPlaying() => _isPlaying;

        public void Update()
        {
            // Intentionally empty until a decoder exists.
        }

        public void Shutdown()
        {
            Console.WriteLine("[MEDIA] Shutting down MediaEngine...");
            _activeVideoCount = 0;
            _isPlaying = false;
            _loadedPath = null;
            Console.WriteLine("[MEDIA] MediaEngine shut down");
        }
    }
}
