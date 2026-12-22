# Bugs and Investigation Log

Purchase/device bugs are recorded here only with evidence. Each entry below was
reproduced with a real compiler or test run during the 2026-12-22 repair pass.

## Confirmed and fixed (2026-12-22)

### BUG-001: Invalid boolean expression in CameraManager
- Status: Fixed
- Date: 2026-12-22
- File: `Assets/PhoneVR/Scripts/Camera/CameraManager.cs`
- Actual: `if (!WebCamTexture.devices.Length == 0)` - `!` applied to an `int`.
- Compiler: CS0023 "Operator '!' cannot be applied to operand of type 'int'".
- Root cause: misplaced negation; the intent was "no devices".
- Fix: `if (WebCamTexture.devices.Length == 0)`.
- Verification: Unity Roslyn compile (editor + Android define sets), 0 errors.

### BUG-002: VRRig used Camera.StereoscopicEye for stereoTargetEye
- Status: Fixed
- Date: 2026-12-22
- File: `Assets/PhoneVR/Scripts/VR/VRRig.cs`
- Actual: `cam.stereoTargetEye = eye;` where `eye` was `Camera.StereoscopicEye`.
- Compiler: CS0029 cannot implicitly convert `StereoscopicEye` to `StereoTargetEyeMask`.
- Fix: `CreateEyeCamera(string, StereoTargetEyeMask)` with
  `StereoTargetEyeMask.Left` / `.Right`.
- Verification: Unity Roslyn compile, 0 errors.

### BUG-003: PhoneVR.Camera namespace shadowed UnityEngine.Camera
- Status: Fixed
- Date: 2026-12-22
- Files: `VRRig.cs`, `PhoneVRManager.cs`
- Actual: unqualified `CameraClearFlags` and `GetComponentInChildren<Camera>()`
  inside `namespace PhoneVR.VR` resolved to the `PhoneVR.Camera` namespace.
- Compiler: CS0234 / CS0118.
- Fix: `UnityEngine.CameraClearFlags` and `UnityEngine.Camera` (aliased as
  `UnityCamera` in VRRig).
- Verification: Unity Roslyn compile, 0 errors.

### BUG-004: SharedMediaSession used VideoPlayer.loop
- Status: Fixed
- Date: 2026-12-22
- File: `Assets/PhoneVR/Scripts/Media/SharedMediaSession.cs`
- Actual: `videoPlayer.loop = loop;`
- Compiler: CS1061 `'VideoPlayer' does not contain a definition for 'loop'`.
- Note: an earlier review declared this a false positive. That was wrong -
  the property is `isLooping`.
- Fix: `videoPlayer.isLooping = loop;` plus a `SetLooping(bool)` helper.
- Verification: Unity Roslyn compile, 0 errors.

### BUG-005: RequiredComponent cycle between PhoneVRManager and its dependencies
- Status: Fixed
- Date: 2026-12-22
- Files: `TrackingManager.cs`, `CameraManager.cs`
- Actual: `PhoneVRManager` required `TrackingManager`/`CameraManager`, and both
  required `PhoneVRManager` back.
- Risk: adding one component recursively adds the other in the Editor.
- Fix: removed the back-references; the dependents only look the manager up.
- Verification: Unity Roslyn compile, 0 errors.

### BUG-006: TrackingManager fabricated positional data
- Status: Fixed
- Date: 2026-12-22
- File: `Assets/PhoneVR/Scripts/Tracking/TrackingManager.cs`
- Actual: `position = Vector3.Lerp(position, Input.acceleration * 0.1f, ...)`
  presented as tilt compensation / position.
- Problem: raw acceleration integrated into a position is not 6DoF tracking.
- Fix: position is always `Vector3.zero`; class documents orientation-only
  (3DoF). Accelerometer flag retained but unused.
- Verification: Unity Roslyn compile, 0 errors; behaviour status = NOT IMPLEMENTED (6DoF).

### BUG-007: Fabricated RTT and packet-loss values
- Status: Fixed
- Date: 2026-12-22
- Files: `USBConnection.cs`, `WiFiConnection.cs`, `ConnectionManager.cs`
- Actual: `GetRTT()` returned 5f (USB) / 15f (Wi-Fi) described as measured;
  `GetPacketLoss()` returned 0f.
- Problem: no ping/echo exists, so those numbers were invented.
- Fix: both now return `-1f` ("not measured"); `ConnectionManager` defaults to
  -1 and `SelectBestConnection` uses a fixed USB-then-Wi-Fi priority instead of
  scoring on fake metrics.
- Verification: Unity Roslyn compile, 0 errors; status = NOT IMPLEMENTED (measurement).

### BUG-008: ProtocolV1 did not compile outside Unity
- Status: Fixed
- Date: 2026-12-22
- File: `Shared/Protocol/ProtocolV1.cs`
- Actual: missing `using System.Linq`; `Quaternion`/`Vector3` from UnityEngine
  in `PoseUpdateMessage`/`PanelTransformMessage`.
- Compiler: CS1061 / CS0246 in WindowsHost.
- Fix: removed the UnityEngine dependency; added protocol-native `Vec3`/`Quat`
  structs; replaced LINQ with Span/Array.Copy.
- Verification: WindowsHost build 0 errors; protocol tests 21/21 pass.

### BUG-009: ProtocolV1 header size was 24 while fields occupied 48 bytes
- Status: Fixed
- Date: 2026-12-22
- File: `Shared/Protocol/ProtocolV1.cs`
- Actual: `HEADER_SIZE = 24`; deserializer read `payloadLength` at offset 46.
- Effect: every frame would be truncated by 24 bytes.
- Fix: `HEADER_SIZE = 48`, explicit offset constants, version validation,
  payload-length/buffer boundary validation, `TryDeserializeHeader`,
  `TrySplitFrames`.
- Verification: 21/21 protocol tests pass (offsets, round-trip, truncation,
  endianness, max payload, stream splitting).

### BUG-010: WindowsHost.csproj referenced a non-existent Shared path and missing files
- Status: Fixed
- Date: 2026-12-22
- File: `WindowsHost/PhoneVRHost.csproj`
- Actual: `..\..\Shared\Protocol\ProtocolV1.cs` (resolved outside the repo) and
  compile includes for `CinemaMode.cs`, `RealRoomMode.cs`, `HostDashboard.cs`
  which do not exist (those types live in `VirtualEnvironment.cs`).
- Fix: `..\Shared\Protocol\ProtocolV1.cs`; removed the three phantom includes;
  dropped the legacy `System.Net.Http` 4.3.4 package.
- Verification: WindowsHost build succeeds.

### BUG-011: WindowsHost missing namespace imports / type shadowing
- Status: Fixed
- Date: 2026-12-22
- Files: `Host/PhoneVRHost.cs`, `VirtualEnvironment/VirtualEnvironment.cs`,
  `Panels/PanelManager.cs`
- Actual: `PhoneVRHost.cs` used `NetworkService`, `MediaEngine`, `PanelManager`,
  `VirtualEnvironment`, `HostDashboard` without their namespaces;
  `VirtualEnvironment` class name collided with its own namespace (CS0118);
  `VirtualEnvironment.cs` missed `System.Collections.Generic` and used
  `PanelInfo` unqualified (it is nested in `PanelManager`).
- Fix: added usings; renamed the class to `VirtualEnvironmentService`;
  qualified `PanelManager.PanelInfo`; added missing `InitializeAsync` methods.
- Verification: WindowsHost build - 0 warnings, 0 errors.

### BUG-012: MediaEngine claimed NVENC/NVDEC support
- Status: Fixed
- Date: 2026-12-22
- File: `WindowsHost/Media/MediaEngine.cs`
- Actual: `HasNVENC = true; HasNVDEC = true;` inside a try/catch that could not
  throw, printed as detected hardware acceleration.
- Fix: `HasNVENC`/`HasNVDEC` are always false (no encoder exists);
  `NvidiaDriverDetected` is a real filesystem probe; decoder documented as not
  implemented.
- Verification: WindowsHost build 0 errors; status = PLACEHOLDER (decoder).

### BUG-013: AndroidManifest.xml would fail merging
- Status: Fixed (unverified by an Android build - APK builds are prohibited)
- Date: 2026-12-22
- File: `Assets/Plugins/Android/AndroidManifest.xml`
- Actual: `android:packageName` (invalid attribute), missing
  `android:exported` on the launcher activity (required API 31+), legacy
  `WRITE_EXTERNAL_STORAGE`, and non-existent Unity 6 components
  `UnityCrashReportReceiver` / `UnityNotificationService`.
- Fix: `package=`, `android:exported="true"`, `READ_MEDIA_VIDEO` with
  `READ_EXTERNAL_STORAGE` capped at API 32, removed phantom components, added
  `uses-feature` entries and landscape orientation.
- Verification: NOT VERIFIED - requires an Android build (out of scope).

### BUG-014: Per-frame material allocation in VirtualPanel
- Status: Fixed
- Date: 2026-12-22
- File: `Assets/PhoneVR/Scripts/UI/PanelManager.cs`
- Actual: `HandleSelectionVisuals()` called `GetComponent<Renderer>()` and
  `renderer.material.color = ...` on every `Update()`.
- Fix: cache the Renderer, use a `MaterialPropertyBlock`, and only update when
  selection changes. Also replaced non-serializable `Guid panelId` field with a
  string-backed property and removed dead drag fields.
- Verification: Unity Roslyn compile, 0 errors (warning UAC1001 gone).

### BUG-015: NetworkService mislabelled Wi-Fi clients as USB
- Status: Fixed
- Date: 2026-12-22
- File: `WindowsHost/Networking/NetworkService.cs`
- Actual: `IsUSBConnection` returned true for any `192.168.*` address.
- Fix: only `192.168.42.*` (Android RNDIS tethering range) is treated as USB,
  with the heuristic documented as such.
- Verification: WindowsHost build 0 errors; classification is still a
  heuristic (UNVERIFIED on hardware).

## Open / Blocked

### BUG-016: ARCore not implemented
- Status: Blocked
- Date: 2026-12-22
- File: `TrackingManager.cs` (`CheckARCoreAvailability` returns false)
- Required: integrate AR Foundation/ARCore session and verify on the Infinix
  Note 50S 5G.

### BUG-017: Hand tracking detector absent
- Status: Blocked
- Date: 2026-12-22
- File: `HandTrackingManager.cs`
- Actual: `handDetected` is hard-coded false; no MediaPipe/ARCore detector.
- Required: integrate a real landmark detector and test on device.

### BUG-018: RTT / packet-loss measurement absent
- Status: Blocked
- Date: 2026-12-22
- Files: `USBConnection.cs`, `WiFiConnection.cs`, `WindowsHost/Networking/NetworkService.cs`
- Required: implement heartbeat echo and compute measured RTT/loss on device.

### BUG-019: Windows host media decoder absent
- Status: Blocked
- Date: 2026-12-22
- File: `WindowsHost/Media/MediaEngine.cs`
- Required: integrate a real decoder (FFmpeg / Media Foundation).

## Entry template

### BUG-XXX: Short title
- Status: Open / Investigating / Fixed / Blocked
- Date:
- Device and OS:
- App/build version:
- Phase:
- Steps to reproduce:
- Expected result:
- Actual result:
- Logs/evidence:
- Root cause:
- Fix attempted:
- Verification result:

Do not add speculative issues as confirmed bugs. Track unverified technical risks in `RISKS_AND_LIMITATIONS.md`.
