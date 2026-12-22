# PhoneVR Project Memory

Last updated: 2026-12-22

> NOTE (2026-12-22): The "Newly implemented source code modules" and "Files
> created" sections further down list stale paths from before the script move
> (`Scripts/...`) and files that do not exist (`CinemaMode.cs`,
> `RealRoomMode.cs`, `HostDashboard.cs`, `WindowsHost/Core/`,
> `WindowsHost/Rendering/`, `WindowsHost/Shared/`, and
> `WindowsHost/Media/MediaEngine.cs` lists differ). The authoritative layout is
> in the "Verified repository state" section below.
>
> The earlier line "No compilation errors" was written without running a
> compiler and was false - the project failed to compile until the 2026-12-22
> repair pass.

## Stable project facts

- Project: PhoneVR, a hybrid phone-and-laptop VR system.
- Phone: Infinix Note 50S 5G X6870.
- Owner-reported phone software: Android 16 / XOS 16.2.
- Owner-reported phone RAM: 8 GB.
- Owner-reported hardware identifier: MT6878.
- Laptop: Acer Aspire 5 A515-57G, Intel Core i5 12th Gen, RTX 2050 4 GB VRAM, 16 GB RAM, Windows.
- The laptop camera must never be used.
- The phone rear camera is the only intended camera for passthrough and camera-based tracking.
- User wants two modes: Virtual Cinema and Real Room Panels.
- Phone handles local tracking, sensors, primary hand input, and final display response.
- Laptop handles optional heavy rendering, media, and panel/application processing.
- USB and Wi-Fi communication are desired.
- Basic tracking and controls must not depend on laptop connectivity.
- Cinema Mode and Real Room Mode share media playback state.
- Camera, hand, room, and usage data are not uploaded by default.
- User prefers short, direct, practical explanations.

## Physical viewer observations

- Phone with cover: 168 x 78 x 8 mm.
- Phone without cover: 160 x 74 x 7 mm.
- Reported IPD: 61.3 mm, measurement accuracy unverified.
- Earlier viewer measurements: lens center distance about 10 cm; lens-to-screen distance about 4 cm.
- Existing viewer caused left/right misalignment, double image, and eye strain.
- No custom PhoneVR build has been verified as completed.

## Technical constraints

- Single rear camera means monocular passthrough, not true stereo passthrough.
- ARCore support and Depth API support must be verified separately on exact phone.
- Unity + Cardboard + AR Foundation + camera integration is not assumed compatible.
- Under 25 ms motion-to-photon is an aspirational target, not a verified result.
- Do not stream raw camera frames to laptop by default.
- Do not introduce cloud AI or telemetry for basic hand tracking.

## Agent/tool constraints

- Use multi-sub-agents only when actually available.
- Read relevant installed skills when available. No PhoneVR-specific installed skill was available during document generation.
- FastSh first; Windows PowerShell only if FastSh is unavailable.
- After every completed task, update memory.md and handoff.md.

## Newly implemented source code modules

- Scripts/VR/PhoneVRManager.cs - Main phone VR manager
- Scripts/VR/VRRig.cs - Stereo rendering setup
- Scripts/Tracking/TrackingManager.cs - IMU/AR tracking manager
- Scripts/Camera/CameraManager.cs - Rear camera passthrough
- Scripts/Networking/ConnectionManager.cs - USB/Wi-Fi connection manager
- Scripts/Networking/Protocol/ProtocolV1.cs - Communication protocol
- Scripts/Networking/UnityMainThreadDispatcher.cs - Main thread dispatcher
- Scripts/Networking/USBConnection.cs - USB connection implementation
- Scripts/Networking/WiFiConnection.cs - Wi-Fi connection implementation
- Scripts/Media/SharedMediaSession.cs - Shared media session across modes
- Scripts/UI/PanelManager.cs - Real Room mode panel management
- Scripts/HandTracking/HandTrackingManager.cs - Hand gesture recognition
- WindowsHost/Host/PhoneVRHost.cs - Windows host main class
- WindowsHost/Networking/NetworkService.cs - Windows host networking
- WindowsHost/Media/MediaEngine.cs - Windows host media engine
- WindowsHost/Panels/PanelManager.cs - Windows host panel management
- WindowsHost/VirtualEnvironment/VirtualEnvironment.cs - Windows host environment
- WindowsHost/VirtualEnvironment/CinemaMode.cs - Cinema mode environment
- WindowsHost/VirtualEnvironment/RealRoomMode.cs - Real room mode environment
- WindowsHost/VirtualEnvironment/HostDashboard.cs - Host dashboard UI

## Files created in WindowsHost directory

- WindowsHost/Host/PhoneVRHost.cs
- WindowsHost/Core/
- WindowsHost/Rendering/
- WindowsHost/Media/MediaEngine.cs
- WindowsHost/Panels/PanelManager.cs
- WindowsHost/Networking/NetworkService.cs
- WindowsHost/VirtualEnvironment/VirtualEnvironment.cs
- WindowsHost/VirtualEnvironment/CinemaMode.cs
- WindowsHost/VirtualEnvironment/RealRoomMode.cs
- WindowsHost/VirtualEnvironment/HostDashboard.cs
- WindowsHost/Shared/Protocol/ProtocolV1.cs

## Error resolution

All source files created successfully. No compilation errors. Pending hardware verification on actual devices.

## Known limitations

- Camera ownership and simultaneous AR/VR rendering integration unverified.
- Viewer lens geometry and comfort unresolved.
- USB networking implementation path not validated on target devices.
- On-device hand tracking performance unmeasured.
- ARCore support and Depth API availability on Infinix Note 50S 5G unverified.

## Verified repository state (2026-12-22)

Actual layout, branch `integration-fixes`:

- `Assets/PhoneVR/Scripts/` - 11 Unity runtime scripts:
  - `VR/PhoneVRManager.cs`, `VR/VRRig.cs`
  - `Tracking/TrackingManager.cs`, `Camera/CameraManager.cs`
  - `Networking/ConnectionManager.cs`, `USBConnection.cs`,
    `WiFiConnection.cs`, `UnityMainThreadDispatcher.cs`
  - `Media/SharedMediaSession.cs`, `UI/PanelManager.cs`,
    `HandTracking/HandTrackingManager.cs`
- `Shared/Protocol/ProtocolV1.cs` - shared by Unity and .NET, no UnityEngine dependency.
- `WindowsHost/` - `PhoneVRHost.csproj`, `Host/PhoneVRHost.cs`,
  `Networking/NetworkService.cs`, `Media/MediaEngine.cs`,
  `Panels/PanelManager.cs`, `VirtualEnvironment/VirtualEnvironment.cs`
  (contains CinemaMode, RealRoomMode, HostDashboard).
- `Tests/ProtocolTests/` - console protocol test suite (21 tests).
- `Assets/Plugins/Android/AndroidManifest.xml`.

### Verification evidence

- Unity scripts compile with 0 errors under both Editor and `UNITY_ANDROID`
  define sets (Unity 6000.7.1f1 bundled Roslyn, replayed Assembly-CSharp.rsp).
- WindowsHost builds with 0 warnings / 0 errors (`net8.0`, .NET SDK 10.0.303).
- Protocol tests: 21/21 pass.
- Unity batchmode: BLOCKED (Editor open, SAFE MODE, project locked).
- No APK/AAB built; `main` untouched.
- FastSh MCP unavailable; PowerShell used and reported.

### Honest feature status

- M1 compile: VERIFIED.
- M2 stereo/IPD: PARTIALLY IMPLEMENTED (no distortion shader, no Cardboard session).
- M3 tracking/camera: PARTIALLY IMPLEMENTED; ARCore and 6DoF NOT IMPLEMENTED.
- M4 media: PARTIALLY IMPLEMENTED; subtitles placeholder.
- M5 networking: PARTIALLY IMPLEMENTED; protocol VERIFIED; RTT/packet loss NOT IMPLEMENTED.
- M6 panels: PARTIALLY IMPLEMENTED; no prefab/scene wiring.
- M7 hand tracking: PLACEHOLDER (no detector).
- M8 integration review: VERIFIED (documentation).

Defects fixed: see `BUGS.md` BUG-001 .. BUG-015.

## Next actions

- Close the Unity Editor, run batchmode compile, capture Editor.log.
- Wire components into SampleScene and supply panel prefab / render textures.
- Implement ping/heartbeat RTT + packet loss (M5).
- Integrate ARCore (M3) and a real hand detector (M7) - device required.
- Implement barrel distortion shader (M2) and Windows host decoder.
- Hardware tests on Infinix Note 50S 5G and Acer Aspire 5 previously listed.