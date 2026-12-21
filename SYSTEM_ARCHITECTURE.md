# System Architecture

## Status

Proposed architecture. No implementation or device compatibility is claimed as verified.

## Core principle

The phone owns the real-time headset loop. The laptop is an optional processing host. Never make immediate head tracking or final display response depend on network round trips.

## Logical architecture

```mermaid
flowchart LR
  subgraph Phone[Android Phone]
    Cam[Rear Camera]
    IMU[IMU and Sensors]
    AR[Local Tracking]
    Hand[Local Hand Tracking]
    Gest[Gesture Engine]
    Comp[VR Compositor]
    Display[Phone Display]
    MediaClient[Media and Panel Client]
    Link[Connection Manager]
    Cam --> AR
    Cam --> Hand
    IMU --> AR
    Hand --> Gest
    AR --> Comp
    Gest --> Comp
    MediaClient --> Comp
    Comp --> Display
    Link <--> MediaClient
  end
  subgraph Laptop[Windows Laptop]
    Host[Host Service]
    Render[Virtual Content Renderer]
    Media[Media Engine]
    Panels[Panel and App Engine]
    Assets[Asset Manager]
    Host <--> Render
    Host <--> Media
    Host <--> Panels
    Host <--> Assets
  end
  Link <--> |USB or Wi-Fi| Host
```

## Phone responsibilities

- Rear-camera access for passthrough and local computer vision.
- Sensor acquisition and local pose updates.
- Tracking state and recentering.
- Basic hand landmark processing and gesture recognition when feasible.
- Final stereo rendering/composition and display.
- Lens distortion correction based on measured viewer optics.
- Local settings and playback/session state.
- Thermal and performance monitoring.
- Network connection management.

## Laptop responsibilities

- Optional high-cost 3D scene or asset processing.
- Media decoding and media session services when beneficial.
- Virtual panel content and application orchestration.
- Advanced features that tolerate network latency.
- Sending content, commands, or rendered assets to the phone.

The laptop must not capture video from its webcam. It must not be required for local head pose updates.

## Modes and shared session

`ModeManager` switches between:
- `CINEMA`: virtual theater environment and one primary video surface.
- `ROOM_PANELS`: rear-camera passthrough with spatial content panels.

A shared `MediaSession` owns media URI, playback position, play state, volume, subtitle track, and playback errors. The mode-specific presentation attaches to this session. A mode transition must not create a second independent player unless the implementation explicitly synchronizes both.

## Data flow

1. Phone samples sensors and updates local pose.
2. Phone camera feeds local passthrough and approved on-device tracking.
3. Local compositor uses the latest pose and locally available content.
4. Phone sends only necessary pose, gesture, and control messages to laptop.
5. Laptop returns content, scene updates, or media information.
6. Phone renders the final view locally.

Do not stream raw camera frames to the laptop by default. Any future opt-in camera streaming requires a separate privacy and performance decision.

## Degraded operation

- Laptop disconnected: keep local tracking, recentering, and any locally available media/control path working.
- Wi-Fi fails: try USB if configured and healthy.
- USB fails: try Wi-Fi if configured and healthy.
- Both fail: show disconnected state and retain local functions.
- Hand tracking lost: disable hand input and freeze selected object transforms.
- Room tracking lost: pause spatial interaction and avoid moving anchors until tracking recovers.
- Thermal pressure: reduce optional rendering, hand model frequency, or laptop offload before compromising essential tracking.

## Architecture invariants

1. Phone rear camera is the only camera source.
2. Laptop camera is never used.
3. Head pose and display response remain local.
4. No camera, hand, or room data upload by default.
5. Shared media state survives mode changes.
6. All unverified hardware assumptions remain labelled.
