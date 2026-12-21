# Hand Tracking

## Goal

Provide basic, reliable local interaction. Hand tracking is optional for the earliest display prototype and must not block cinema playback.

## Processing location

Phone performs primary hand landmark detection and basic gesture recognition when feasible. Laptop-side advanced inference is optional and must never be required for basic controls.

## Initial gestures

| Gesture | Action |
|---|---|
| Point | Move cursor/highlight. |
| Pinch and release | Select/click. |
| Pinch and hold, then move | Grab and move panel. |
| Pinch resize handle and move | Resize panel. |
| Swipe while pointing at scrollable content | Scroll content. |

Implement point and pinch first. Add manipulation only after selection is stable.

## Confidence and state

Use landmark confidence and temporal stability. Avoid fixed pixel distances as the only pinch threshold because apparent finger distance changes with depth and camera perspective. Consider hand-scale-normalized thresholds and separate pinch-start/release thresholds.

## Failure behavior

- Hand leaves camera field of view: disable hand input.
- Confidence falls below threshold: cancel or release active gesture safely.
- Tracking resumes: require a neutral pose before accepting a new gesture.
- Laptop disconnects: basic local gestures continue if phone processing is available.

## Privacy

Hand landmarks and camera frames remain on-device by default. No cloud AI or telemetry is required for gesture recognition.
