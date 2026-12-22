# Changelog

## 2026-12-22 - Compilation repair and real verification pass
- Fixed all confirmed compile errors in the Unity scripts:
  - `CameraManager`: invalid `!WebCamTexture.devices.Length == 0` (CS0023).
  - `VRRig`: `StereoscopicEye` -> `StereoTargetEyeMask` (CS0029); resolved
    `PhoneVR.Camera` namespace shadowing of `Camera`/`CameraClearFlags`.
  - `PhoneVRManager`: qualified `UnityEngine.Camera`; wired IPD into `VRRig`.
  - `SharedMediaSession`: `VideoPlayer.loop` -> `isLooping` (CS1061).
- Removed `RequireComponent` cycle between `PhoneVRManager` and its dependents.
- Removed fabricated data: hard-coded RTT/packet-loss (now -1 = not measured),
  accelerometer-derived fake position, unconditional NVENC/NVDEC claim.
- `ProtocolV1`: removed UnityEngine dependency, fixed 24 -> 48-byte header,
  added offset constants, version/length validation, `TryDeserializeHeader`,
  `TrySplitFrames`.
- `PhoneVRHost.csproj`: corrected `..\Shared` path, removed three non-existent
  compile items and the legacy `System.Net.Http` package.
- `WindowsHost`: added missing namespace imports, renamed
  `VirtualEnvironment` -> `VirtualEnvironmentService` (name shadowing),
  qualified `PanelManager.PanelInfo`, added `InitializeAsync`/`Shutdown`.
- `VRRig`: separate per-eye RenderTextures; `CameraManager`: runtime permission
  request and texture leak fix; `VirtualPanel`: MaterialPropertyBlock instead
  of per-frame `renderer.material`.
- `AndroidManifest.xml`: valid `package`, `android:exported`, modern media
  permissions, removed non-existent Unity 6 components (unverified by build).
- Added `Tests/ProtocolTests` suite (21 tests, all passing).
- Added `.gitignore` entry for `[Bb]in/`.
- Documentation corrected to stop claiming completion without evidence:
  `COMPLETION_REPORT.md`, `BUGS.md`, `handoff.md`, `memory.md`, `TASKS.md`,
  `docs/INTEGRATION_PLAN.md`.

## 2026-12-21
- Created consolidated PhoneVR documentation baseline.
- Updated architecture for phone-local tracking and display with optional Windows host processing.
- Added explicit laptop-camera prohibition and phone-rear-camera-only rule.
- Added Cinema Mode and Real Room Panels requirements with shared playback state.
- Added USB/Wi-Fi networking goals and degraded-mode behavior.
- Added agent, skills, FastSh/PowerShell, memory, and handoff workflow rules.
- No application implementation or hardware test was performed.
