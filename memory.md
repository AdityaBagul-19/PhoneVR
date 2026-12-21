# PhoneVR Project Memory

Last updated: 2026-12-21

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

## Next actions

- Test minimal stereo/Cardboard scene on target phone.
- Verify rear-camera passthrough independently.
- Test camera + tracking + rendering coexistence.
- Only then proceed with full feature implementation.