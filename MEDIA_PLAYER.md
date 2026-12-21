# Media Player

## Product behavior

Cinema Mode and Real Room Mode share one media session.

## Shared state

- Media identifier or local content URI.
- Playback position.
- Playing/paused state.
- Volume.
- Subtitle selection and enabled state.
- Playback speed if supported.
- Aspect ratio and display fit mode.
- Playback error and buffering state.

## MVP scope

Start with local downloaded video. Verify codecs and hardware decoding on the phone and laptop before promising format coverage. Use platform media APIs or a validated FFmpeg integration.

## Mode switching

Mode switching changes the presentation surface, not the media session. Preserve playback position and play state. If the renderer must be recreated, capture a timestamp and restore with measured tolerance.

## Controls

Play, pause, seek, volume, subtitles, screen size, screen distance, and aspect ratio. Prioritize accessible gaze/touch controls before hand gestures are ready.

## Later formats

SBS 3D, 360-degree video, and online browser playback are future capabilities. Define and test each separately. Do not imply that ordinary 2D playback automatically supports them.
