# Development Roadmap

## Phase 0: Project and environment
Create reproducible Android and Windows development environments. Record exact tool versions. Preserve all project-owner constraints.

## Phase 1: Optical and Cardboard proof
Build the smallest stereo viewer scene. Verify lens alignment, eye fusion, recentering, display refresh, and comfort before adding complex features.

## Phase 2: Local tracking proof
Verify available sensors and ARCore support on the exact phone. Test local pose updates and tracking-loss recovery.

## Phase 3: Rear-camera passthrough proof
Use only the phone rear camera. Validate camera visibility through the viewer, camera ownership, delay, alignment, heat, and comfort.

## Phase 4: Shared media player
Play a local video in a simple virtual screen. Implement shared playback state and mode-independent session handling.

## Phase 5: Cinema Mode
Add a simple theater environment and controls.

## Phase 6: Real Room panel
Add passthrough and one panel. Validate stable placement before adding more panels.

## Phase 7: USB and Wi-Fi host link
Implement versioned protocol, connection manager, telemetry, reconnect, and fallback. Keep local head tracking independent.

## Phase 8: Hand tracking
Add on-device point and pinch. Add grab, move, resize, and swipe only after basic gestures are stable.

## Phase 9: Performance and privacy hardening
Measure latency, thermal, battery, memory, and network behavior. Review permissions and dependencies.

## Phase 10: Expansion
Consider multiple panels, SBS 3D, 360 video, browser panels, advanced host rendering, and optional AI only after MVP stability.
