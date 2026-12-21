# Product Requirements Document

## 1. Product definition

PhoneVR is a hybrid phone-and-laptop VR system. The Android phone is placed in a compatible phone VR viewer and acts as the headset's sensing, tracking, and display device. A Windows laptop can provide heavier processing and virtual content.

The first product goal is comfortable video viewing, not a full standalone mixed-reality operating system. Two viewing modes are required: Virtual Cinema and Real Room Panels.

## 2. Target hardware

### Phone
- Infinix Note 50S 5G, model X6870.
- Android 16, as reported by the project owner.
- 8 GB RAM, as reported by the project owner.
- MediaTek hardware identifier MT6878, as reported by the project owner.
- Rear camera, display, gyroscope, accelerometer, and other available motion sensors.
- Physical dimensions reported by owner: 160 x 74 x 7 mm without cover; 168 x 78 x 8 mm with cover.
- Reported IPD: 61.3 mm. Measurement method and accuracy are unverified.

### Laptop
- Acer Aspire 5 A515-57G.
- Intel Core i5 12th Generation.
- NVIDIA RTX 2050 with 4 GB VRAM.
- 16 GB system RAM.
- Windows development environment.

The laptop camera is explicitly out of scope and must not be accessed.

## 3. Users and primary use cases

Primary user: project owner and early testers using the target phone and a compatible viewer.

Use cases:
- Watch downloaded movies on a large virtual cinema screen.
- Watch videos on floating panels over a camera view of the real room.
- Switch between cinema and room-panel modes without losing playback position.
- Use head movement and basic hand gestures to interact.
- Continue basic headset tracking and interaction if the laptop disconnects.

## 4. Product modes

### 4.1 Virtual Cinema Mode
- Render a virtual cinema or theater environment.
- Display a large video screen.
- Support play, pause, seek, volume, subtitles, and playback position.
- Support common local video formats through a validated media pipeline.
- Preserve playback position when changing modes.
- Treat SBS 3D and 360-degree playback as later capabilities unless validated in the MVP.

### 4.2 Real Room Mode
- Use the phone rear camera for camera passthrough.
- Use on-device tracking where supported to estimate device pose and anchor panels.
- Display one or more floating video/application panels.
- Allow panel placement, movement, resizing, and selection.
- Provide clear tracking-loss and camera-permission states.
- Do not use the laptop camera.
- Clearly disclose that a single rear camera does not provide true stereoscopic passthrough.

## 5. Shared media experience

Both modes use one shared playback session and media state. Mode switching must preserve media identity, playback position, play/pause state, subtitle selection, and volume where technically possible.

The initial media scope is local downloaded video. Network streaming and online browser content are separate optional features and must not be assumed for the first milestone.

## 6. Device responsibility requirements

The phone is responsible for:
- Rear-camera capture and passthrough.
- IMU and local head tracking.
- AR pose tracking if compatible.
- Primary hand tracking and basic gestures if feasible.
- Immediate head-motion response.
- Final stereo display, lens correction, and local composition.
- Thermal monitoring and graceful quality reduction.

The laptop may be responsible for:
- Heavy virtual environment rendering.
- Video decoding or media services.
- Panel/application content.
- Asset preparation and management.
- Optional advanced gesture or AI processing.

Basic head tracking, display response, and essential controls must not depend on laptop round trips.

## 7. Functional requirements

| ID | Requirement | Priority | Acceptance criteria |
|---|---|---:|---|
| FR-001 | Launch on target Android phone | Must | Install and launch on the target phone; record OS/build details. |
| FR-002 | Render stereo VR view | Must | Left/right views render in the viewer and can be inspected for alignment. |
| FR-003 | Local head response | Must | Head movement updates the phone display without waiting for laptop messages. |
| FR-004 | Recenter | Must | User can reset the forward direction and verify the new center. |
| FR-005 | Rear-camera passthrough | Should | Rear-camera image appears in Real Room Mode after permission is granted. |
| FR-006 | Room pose tracking | Should | Tracking state and pose are available locally when supported. |
| FR-007 | Cinema mode | Must | Local video appears on a virtual screen with basic playback controls. |
| FR-008 | Real Room panels | Should | One video panel can be displayed over passthrough. |
| FR-009 | Shared playback state | Must | Switching modes does not reset the current video position. |
| FR-010 | USB communication | Should | Phone and laptop exchange versioned test messages over a documented USB path. |
| FR-011 | Wi-Fi communication | Should | Phone and laptop exchange versioned test messages over local Wi-Fi. |
| FR-012 | Connection selection | Could | Link manager selects a healthy path using measured health data. |
| FR-013 | Basic hand input | Could | Point and pinch events are generated locally when tracking is available. |
| FR-014 | Laptop disconnect fallback | Must | Phone tracking and local essential controls remain responsive without laptop. |
| FR-015 | Local privacy | Must | App does not upload camera frames, hand landmarks, room maps, or usage analytics. |
| FR-016 | Laptop camera exclusion | Must | No laptop camera API, capture device, or webcam dependency is used. |

## 8. Non-functional requirements

| ID | Requirement | Target / acceptance |
|---|---|---|
| NFR-001 | Comfort | Start seated; provide recentering and alignment checks; stop testing if discomfort occurs. |
| NFR-002 | Latency | Measure motion-to-photon and network latency separately. Under 25 ms motion-to-photon is an ambitious target, not a guarantee. |
| NFR-003 | Resilience | Loss of laptop connection must not stop local head tracking. |
| NFR-004 | Thermal | Monitor thermal state and reduce quality or pause heavy work before unsafe overheating. |
| NFR-005 | Privacy | Camera, hand, and room processing stays on-device by default. |
| NFR-006 | Maintainability | Use modular components and documented interfaces. |
| NFR-007 | Verifiability | Every completed milestone has recorded device/build/test evidence. |

## 9. Out of scope for initial MVP

- True stereoscopic passthrough.
- Quest-class tracking guarantees.
- Full native Android app mirroring.
- Multi-user collaboration.
- Cloud accounts, analytics, or cloud sync.
- AI-dependent basic interaction.
- Guaranteed sub-millisecond end-to-end latency.
- Full room reconstruction or persistent digital twin.

## 10. Risks and assumptions

See `RISKS_AND_LIMITATIONS.md` and `HARDWARE_COMPATIBILITY.md`. ARCore support, Depth API availability, camera/AR/VR coexistence, hand-tracking speed, and thermal performance are not confirmed until tested on the actual phone.
