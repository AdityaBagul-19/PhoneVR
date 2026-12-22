using System;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

namespace PhoneVR.Media
{
    /// <summary>
    /// Shared media session used by both Cinema Mode and Real Room Mode.
    /// When switching modes, playback state is preserved.
    /// </summary>
    public class SharedMediaSession : MonoBehaviour
    {
        public static SharedMediaSession Instance { get; private set; }

        [Header("Video Player")]
        public VideoPlayer videoPlayer;
        public RawImage videoDisplay;
        public TextMesh subtitleDisplay;

        [Header("State")]
        public bool isPlaying = false;
        public double playbackPosition = 0.0;
        public float volume = 1.0f;
        public string currentVideoPath = "";
        public int currentSubtitleTrack = -1;
        public float aspectRatio = 16f / 9f;

        [Header("Controls")]
        public bool loop = false;
        public float playbackSpeed = 1.0f;

        private double _seekTarget = -1.0;
        private bool _pendingSeek = false;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
            if (videoPlayer != null)
            {
                // VideoPlayer exposes `isLooping`, not `loop`. The previous code
                // used `videoPlayer.loop`, which does not compile (CS1061).
                videoPlayer.isLooping = loop;
                videoPlayer.playOnAwake = false;
                videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;

                videoPlayer.prepareCompleted += OnVideoPrepared;
                videoPlayer.loopPointReached += OnVideoEnded;
            }
        }

        void Update()
        {
            if (videoPlayer != null && isPlaying)
            {
                playbackPosition = videoPlayer.time;
            }

            if (_pendingSeek && _seekTarget >= 0)
            {
                Seek(_seekTarget);
                _pendingSeek = false;
            }
        }

        public bool LoadVideo(string videoPath)
        {
            if (videoPlayer == null) return false;

            currentVideoPath = videoPath;
            videoPlayer.url = videoPath;

            try
            {
                videoPlayer.Prepare();
                Debug.Log($"[SharedMediaSession] Loading video: {videoPath}");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SharedMediaSession] Failed to load video: {ex.Message}");
                return false;
            }
        }

        private void OnVideoPrepared(VideoPlayer source)
        {
            Debug.Log("[SharedMediaSession] Video prepared");
            isPlaying = false; // Ready but not playing
            playbackPosition = 0;
        }

        public void Play()
        {
            if (videoPlayer == null) return;

            if (!videoPlayer.isPrepared)
            {
                videoPlayer.Prepare();
                return;
            }

            videoPlayer.Play();
            isPlaying = true;
            Debug.Log("[SharedMediaSession] Play");
        }

        public void Pause()
        {
            if (videoPlayer == null) return;

            videoPlayer.Pause();
            isPlaying = false;
            Debug.Log("[SharedMediaSession] Pause");
        }

        public void TogglePlayPause()
        {
            if (isPlaying) Pause(); else Play();
        }

        public void Seek(double seconds)
        {
            if (videoPlayer == null) return;

            if (!videoPlayer.isPrepared)
            {
                _seekTarget = seconds;
                _pendingSeek = true;
                return;
            }

            seconds = Mathf.Clamp((float)seconds, 0f, (float)videoPlayer.length);
            videoPlayer.time = seconds;
            playbackPosition = seconds;
            Debug.Log($"[SharedMediaSession] Seek to {seconds}s");
        }

        public void SetVolume(float volume)
        {
            this.volume = Mathf.Clamp01(volume);
            if (videoPlayer != null)
            {
                videoPlayer.SetDirectAudioVolume(0, this.volume);
            }
        }

        public void SetSubtitleTrack(int trackIndex)
        {
            currentSubtitleTrack = trackIndex;
            // Subtitle handling depends on video format and player
            Debug.Log($"[SharedMediaSession] Subtitle track: {trackIndex}");
        }

        public void SetAspectRatio(float ratio)
        {
            aspectRatio = ratio;
            // Apply aspect ratio to video display
            if (videoDisplay != null)
            {
                var rect = videoDisplay.GetComponent<RectTransform>();
                if (rect != null)
                {
                    rect.sizeDelta = new Vector2(ratio * 100f, 100f);
                }
            }
        }

        public void SetLooping(bool shouldLoop)
        {
            loop = shouldLoop;
            if (videoPlayer != null)
            {
                videoPlayer.isLooping = shouldLoop;
            }
        }

        public void SetPlaybackSpeed(float speed)
        {
            playbackSpeed = Mathf.Clamp(speed, 0.5f, 2.0f);
            if (videoPlayer != null)
            {
                videoPlayer.playbackSpeed = playbackSpeed;
            }
        }

        public double GetPlaybackPosition()
        {
            return playbackPosition;
        }

        public bool GetIsPlaying()
        {
            return isPlaying;
        }

        private void OnVideoEnded(VideoPlayer source)
        {
            isPlaying = false;
            if (loop)
            {
                Play();
            }
        }

        void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
