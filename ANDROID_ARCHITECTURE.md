# Android Architecture

## Responsibilities

The Android app owns camera access, sensors, local tracking, local interaction, final VR display, and thermal management.

## Suggested modules

| Module | Responsibility |
|---|---|
| `CameraManager` | Rear-camera permission, lifecycle, capture state, passthrough texture. |
| `SensorManager` | Gyroscope, accelerometer, timestamps, sensor availability. |
| `TrackingManager` | AR pose, tracking state, recentering, anchors. |
| `HandTracker` | On-device hand landmarks and confidence. |
| `GestureEngine` | Point, pinch, grab, release, resize, swipe events. |
| `ModeManager` | Cinema and Real Room mode transitions. |
| `MediaSession` | Shared playback state. |
| `PanelManager` | Panel placement, movement, sizing, selection. |
| `VRCompositor` | Stereo views, local composition, distortion correction. |
| `NetworkManager` | USB/Wi-Fi path status and message transport. |
| `ThermalManager` | Thermal status and quality adaptation. |
| `LocalSettings` | Local preferences and panel layout persistence. |

## Lifecycle

- Ask for camera permission only when the user enters a feature that needs it.
- Stop or release camera resources safely when leaving passthrough or the app backgrounds.
- Recover from permission denial without crashing.
- Handle activity recreation and device orientation/lifecycle changes.
- Never assume tracking is valid immediately after resume.

## Camera

Use only the phone rear camera. Provide a camera alignment preview and confirm that the physical viewer does not obstruct the lens. Camera passthrough is monocular and may be delayed relative to head movement.

## Sensors and tracking

Use timestamps and sensor coordinate-frame documentation. Distinguish raw IMU data from AR pose estimates. Recenter should adjust the user-facing reference frame without falsifying the underlying sensor readings.

## Hand tracking

Run primary hand tracking locally if performance allows. Basic point and pinch must not require laptop inference. When confidence is low or the hand leaves the camera field of view, disable gesture input and freeze active manipulation.

## Display

Measure actual refresh rate and rendering frame time. Stereo layout, eye separation, lens centers, distortion, and phone placement must be calibrated to the physical viewer. Do not assume generic Cardboard values match the custom viewer.

## Thermal behavior

Track sustained frame time, thermal status, and battery drain. Reduce optional effects or hand-tracking frequency under load. Stop or warn on unsafe temperatures rather than trying to maintain a target at all costs.
