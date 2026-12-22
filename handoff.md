# PhoneVR Handoff

Updated: 2026-12-22
Branch: `integration-fixes`

## Current phase

Source compiles. Not device-verified. No APK has been built (and none may be
built in this task).

## What was actually verified this pass

| Check | Result |
|---|---|
| Unity script compile (Editor define set) | 0 errors - Unity 6000.7.1f1 bundled Roslyn csc |
| Unity script compile (Android define set) | 0 errors - same compiler, `UNITY_ANDROID` |
| WindowsHost build (`net8.0`) | Build succeeded, 0 warnings, 0 errors |
| Protocol tests (`Tests/ProtocolTests`) | 21/21 passed on .NET 8.0.28 |
| Unity batchmode open | BLOCKED - Editor open on project (SAFE MODE, holds lock) |
| Android/Gradle build | BLOCKED by policy (no APK/AAB) |

Rebuild commands (PowerShell, since FastSh MCP is unavailable):

```powershell
$env:DOTNET_ROOT = "D:\Unity\Editors\6000.7.1f1\Editor\Data\DotNetSdk"
& "$env:DOTNET_ROOT\dotnet.exe" build "WindowsHost\PhoneVRHost.csproj" -c Release
& "$env:DOTNET_ROOT\dotnet.exe" build "Tests\ProtocolTests\ProtocolTests.csproj" -c Release
& "C:\Program Files\dotnet\dotnet.exe" "Tests\ProtocolTests\bin\Release\net8.0\PhoneVR.ProtocolTests.dll"
```

For Unity: close the Editor, then
`Unity.exe -batchmode -nographics -quit -projectPath "<project>" -logFile "<log>"`.

## What changed

See `CHANGELOG.md` and `BUGS.md` (BUG-001 .. BUG-019). Highlights:
- Fixed the compile errors in `CameraManager`, `VRRig`, `PhoneVRManager`,
  `SharedMediaSession`, `ProtocolV1`, `PhoneVRHost.csproj`, and the Windows host
  namespace/type errors.
- Removed all fabricated data (RTT, packet loss, position from accelerometer,
  NVENC/NVDEC claim).
- `ProtocolV1` header corrected to 48 bytes and covered by tests.

## Honest feature status

| Area | Status |
|---|---|
| M1 structure / compile | VERIFIED (compile) |
| M2 stereo + IPD | PARTIALLY IMPLEMENTED (no distortion shader, no Cardboard session) |
| M3 gyro tracking + passthrough | PARTIALLY IMPLEMENTED (3DoF only; ARCore/6DoF NOT IMPLEMENTED) |
| M4 media session | PARTIALLY IMPLEMENTED (no device playback test) |
| M5 networking + protocol | PARTIALLY IMPLEMENTED (protocol VERIFIED; RTT/loss NOT IMPLEMENTED) |
| M6 panels / Real Room | PARTIALLY IMPLEMENTED (no prefabs/scene wiring) |
| M7 hand tracking | PLACEHOLDER (no detector) |
| M8 integration review | VERIFIED (documentation) |

## Next task

1. Close the Unity Editor and run a batchmode compile to capture `Editor.log`.
2. Open the project in the Editor; leave SAFE MODE. Confirm 0 errors in console.
3. Scene wiring: add `PhoneVRManager`, `TrackingManager`, `CameraManager`,
   `VRRig`, `SharedMediaSession`, `PanelManager` to `SampleScene`; assign a
   panel prefab; assign per-eye render textures.
4. Implement a real ping/heartbeat echo for RTT and packet loss (M5).
5. Integrate ARCore session (M3) and a real hand detector (M7) - both need the
   target device to verify.
6. Implement the barrel-distortion shader for `VRRig` (M2).
7. Implement a real decoder in `WindowsHost/Media/MediaEngine.cs`.
8. Verify `AndroidManifest.xml` with an actual Android build when APK builds
   are permitted again.

## Open blockers

- Unity Editor holds the project lock; batchmode verification pending.
- No Infinix Note 50S 5G / Acer Aspire 5 / physical viewer available.
- AndroidManifest.xml unverified by Gradle (APK build prohibited).
- FastSh MCP unavailable (`fastsh-windows-x86_64.exe` missing on this machine).

## Boundaries to keep

- Do not use the laptop camera.
- Phone rear camera is the only camera source.
- Phone owns immediate head tracking and final display response.
- Laptop is optional heavy processing.
- Cinema Mode and Real Room Mode share playback state.
- Camera, hand, room, and usage data stay local by default.
- No APK/AAB builds during this task.
- `main` must remain untouched.
