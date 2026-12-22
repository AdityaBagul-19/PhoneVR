# PhoneVR Integration Plan
## Based on Source-Level Verification of PhoneVR + CardboardXR

**Date:** 2026-12-21  
**Branch:** `integration-fixes` (to be created)  
**Unity Version:** 6000.7.1f1  
**Status:** Verified Plan - Ready for Implementation

---

## Executive Summary

After inspecting the actual PhoneVR repository (`D:\Aditya\Projects\PhonePcVR\Phone PC VR`) and comparing it with CardboardXR's documented architecture, the following integration plan identifies every verified issue, required repair, component adaptation, external dependency, and hardware-test blocker.

---

## Critical Verified Issues in Current PhoneVR Repository

### 1. Unity Project Structure Issues (BLOCKING)
- **ISSUE-001**: All 12 PhoneVR C# scripts are in `/Scripts/` (project root), NOT inside `/Assets/Scripts/`. Unity does NOT compile C# scripts outside `/Assets/`.
- **ISSUE-002**: `SampleScene.unity` is the default Unity template scene containing no VR components.
- **ISSUE-003**: No `AndroidManifest.xml` exists in `Assets/Plugins/Android/`.
- **ISSUE-004**: No XR packages installed in `Packages/manifest.json` (no AR Foundation, ARCore XR Plugin, or Cardboard XR Plugin).
- **ISSUE-005**: No `.csproj` or `.sln` exists in `WindowsHost/` - the 5 C# files cannot be compiled with `dotnet build`.

### 2. Confirmed C# Compilation & Logic Errors in PhoneVR Scripts
| File | Line(s) | Exact Issue | Severity |
|------|---------|-------------|----------|
| `Scripts/Tracking/TrackingManager.cs` | 48, 128 | `Input.gyroid` does NOT exist in Unity API (typo for `Input.gyro`). | CRITICAL (Compile Error) |
| `Scripts/Tracking/TrackingManager.cs` | 1-14 | Missing `using PhoneVR.VR;` and `using PhoneVR.Camera;` for `[RequireComponent]`. | CRITICAL (Compile Error) |
| `Scripts/VR/PhoneVRManager.cs` | 11-12 | `[RequireComponent(typeof(TrackingManager))]` and `[RequireComponent(typeof(CameraManager))]` missing namespaces. | CRITICAL (Compile Error) |
| `Scripts/Camera/CameraManager.cs` | 42 | `SystemInfo.supportsCamera` does NOT exist in Unity API. | CRITICAL (Compile Error) |
| `Scripts/Networking/Protocol/ProtocolV1.cs` | 64-65, 92-93 | Uses `Quaternion`/`Vector3` without `using UnityEngine;`. Uses `.Skip()/.Take()` without `using System.Linq;`. | CRITICAL (Compile Error) |
| `Scripts/Networking/Protocol/ProtocolV1.cs` | 14, 114-149 | `HEADER_SIZE = 24` but actual serialized header is **48 bytes** (1+1+16+4+8+16+2=48). Deserializer reads offsets up to 46-47 while checking `< 24`. | CRITICAL (Bug) |
| `Scripts/Networking/USBConnection.cs` | 21, 91, 96 | Hardcodes `127.0.0.1` (only works with `adb reverse`). `GetRTT()` returns fake `5f`, `GetPacketLoss()` returns fake `0f`. | HIGH (Fake/Incomplete) |
| `Scripts/Networking/WiFiConnection.cs` | 106, 111 | `GetRTT()` returns fake `15f`, `GetPacketLoss()` returns fake `0f`. | HIGH (Fake/Incomplete) |
| `Scripts/Media/SharedMediaSession.cs` | 44 | `videoPlayer.loop = loop;` — property does not exist (`videoPlayer.isLooping`). | CRITICAL (Compile Error) |
| `Scripts/HandTracking/HandTrackingManager.cs` | 64-73, 121-126 | Completely stubbed (`handDetected = false; return false;`). | HIGH (Placeholder) |
| `WindowsHost/Host/PhoneVRHost.cs` | 53-57, 76-77 | Missing `using` directives for sub-namespaces. Calls `InitializeAsync()` and `Shutdown()` on classes missing them. | CRITICAL (Compile Error) |
| `WindowsHost/Media/MediaEngine.cs` | 29-39 | Fake NVENC/NVDEC detection (`HasNVENC = true; HasNVDEC = true;`). No actual decoding. | HIGH (Fake/Incomplete) |
| `WindowsHost/VirtualEnvironment/VirtualEnvironment.cs` | 35, 58, 79 | Uses `List<PanelInfo>` and `PhoneVRHost` without `using` directives. Empty render methods. | CRITICAL (Compile Error) |

---

## Verified File Classification

### A. PhoneVR Files to Keep (After Repair & Relocation to `Assets/PhoneVR/Scripts/`)
| Current Path | Target Path | Action |
|--------------|-------------|--------|
| `Scripts/VR/PhoneVRManager.cs` | `Assets/PhoneVR/Scripts/VR/PhoneVRManager.cs` | Repair namespaces, wire stereo rig + viewer profile + mode switch |
| `Scripts/VR/VRRig.cs` | `Assets/PhoneVR/Scripts/VR/VRRig.cs` | Replace single-target broken stereo with dual-viewport + distortion shader |
| `Scripts/Tracking/TrackingManager.cs` | `Assets/PhoneVR/Scripts/Tracking/TrackingManager.cs` | Fix `Input.gyroid` → `Input.gyro`, add gyro sensor fusion + drift handling + ARCore fallback |
| `Scripts/Camera/CameraManager.cs` | `Assets/PhoneVR/Scripts/Camera/CameraManager.cs` | Fix `SystemInfo.supportsCamera`, add runtime permission + monocular passthrough lifecycle |
| `Scripts/Networking/ConnectionManager.cs` | `Assets/PhoneVR/Scripts/Networking/ConnectionManager.cs` | Repair with real ping/RTT measurement, hysteresis, sequence validation |
| `Scripts/Networking/Protocol/ProtocolV1.cs` | `Shared/Protocol/ProtocolV1.cs` (pure C#, no UnityEngine!) | Fix 48-byte header bug, replace Unity structs with float arrays for WindowsHost sharing |
| `Scripts/Networking/UnityMainThreadDispatcher.cs` | `Assets/PhoneVR/Scripts/Networking/UnityMainThreadDispatcher.cs` | Keep as-is |
| `Scripts/Networking/USBConnection.cs` | `Assets/PhoneVR/Scripts/Networking/USBConnection.cs` | Add proper framing (length-prefix), real RTT ping, tethering/ADB documentation |
| `Scripts/Networking/WiFiConnection.cs` | `Assets/PhoneVR/Scripts/Networking/WiFiConnection.cs` | Add UDP discovery/framing, real RTT ping, packet loss tracking |
| `Scripts/Media/SharedMediaSession.cs` | `Assets/PhoneVR/Scripts/Media/SharedMediaSession.cs` | Fix `isLooping`, add SRT subtitle parser, mode-switch state preservation |
| `Scripts/UI/PanelManager.cs` | `Assets/PhoneVR/Scripts/UI/PanelManager.cs` | Add gaze raycast, drag/resize/close handles, attach SharedMediaSession texture |
| `Scripts/HandTracking/HandTrackingManager.cs` | `Assets/PhoneVR/Scripts/HandTracking/HandTrackingManager.cs` | Clean interface with MediaPipe adapter hook (honestly reports unavailable until plugin added) |

### B. Windows Host Files to Keep & Repair
| Path | Action |
|------|--------|
| `WindowsHost/PhoneVR.WindowsHost.csproj` | **NEW** — .NET 8 project file referencing `Shared/Protocol/` |
| `WindowsHost/Host/PhoneVRHost.cs` | Fix namespaces, lifecycle methods, add real command routing |
| `WindowsHost/Networking/NetworkService.cs` | Fix framing to match `ProtocolV1` 48-byte header, add real RTT heartbeat |
| `WindowsHost/Media/MediaEngine.cs` | Remove fake NVENC/NVDEC hardcoding; honest capability check + media catalog |
| `WindowsHost/Panels/PanelManager.cs` | Add JSON serialization and sync events |
| `WindowsHost/VirtualEnvironment/VirtualEnvironment.cs` | Fix missing `using`s, add mode state sync + console dashboard commands |

### C. CardboardXR Components to Adapt (Apache 2.0 License — Verified Compatible)
| Concept / Pattern from CardboardXR | Source Verified | Integration Approach |
|--------------------------------------|-----------------|----------------------|
| Custom stereo rendering + barrel distortion | Confirmed from CardboardXR README: avoids loader conflict between AR Foundation and Cardboard XR Plugin | Implement clean URP-compatible split-screen stereo + barrel distortion shader (Apache 2.0 attribution if porting math) |
| Viewer QR profile calibration + manual IPD/lens offsets | Confirmed from CardboardXR README | Add `ViewerProfile` data model + manual calibration controls + QR parser stub (ZXing/camera hook flagged for hardware test) |
| Gyroscope fusion + optional `predictionMs` | Confirmed from CardboardXR README | Implement complementary filter / drift damping + configurable prediction (default 0 ms until measured) |
| Single Core scene + additive Mode scenes (`Cinema`, `RealRoom`) | Confirmed from CardboardXR README | Organize scene architecture cleanly with persistent `Core` manager |
| Session log tagging (`[Pose]`, `[AR]`, `[Hands]`, `[Frames]`, `[Stereo]`) | Confirmed from CardboardXR README | Add lightweight tagged logger writing to `Application.persistentDataPath/session.log` |
| Gaze + pinch interaction order (`PinchRouter` pattern) | Confirmed from CardboardXR README | Implement gaze reticle + tap/screen fallback + gesture router |
| Thermal / FPS / render-scale adaptation | Confirmed from CardboardXR README | Add frame-time monitor + Android thermal API wrapper + adaptive render scale |

**Important Verification Note:** Direct raw-source GitHub fetches for CardboardXR `.cs` files returned fetch errors in this environment. Only CardboardXR's `README.md` was directly verified. Therefore, we will NOT copy unverified code or claim line-by-line inspection of CardboardXR's internal `.cs` files; we will implement clean, properly documented PhoneVR code following CardboardXR's verified architectural patterns and Apache 2.0 licensing rules.

### D. External Packages Required (Priority-Ordered)
| Package | Purpose | Status / Priority |
|---------|---------|-------------------|
| `com.unity.xr.management` | XR loader lifecycle management | Evaluate for M6 (ARCore) |
| `com.unity.xr.arfoundation` | ARCore session, camera, planes, anchors | Deferred to M6 spike — verify Unity `6000.7.1f1` compatibility first |
| `com.unity.xr.arcore` | Android ARCore loader | Deferred to M6 spike — verify Infinix Note 50S 5G support on-device |
| MediaPipe Unity Plugin (`homuler/MediaPipeUnityPlugin`) | On-device hand landmarks | Deferred to M11 spike — verify MT6878 + Unity 6000.7 compatibility |
| WebRTC (`com.unity.webrtc` / Unity Render Streaming) | Low-latency PC video streaming | **DEFERRED** — do not add until TCP/local media tests prove WebRTC is justified |
| Google Cardboard XR Plugin | Classic 3DoF stereo | **NOT ADDED** — conflicts with AR Foundation single-XR-loader constraint (per CardboardXR README) |

### E. License Restrictions
- **CardboardXR**: Apache 2.0 — compatible (retain notice if porting code).
- **MediaPipeUnityPlugin**: Apache 2.0 (MIT/Apache per repo) — verify exact package license before importing.
- **ALVR**: GPL-3.0 / MIT (verify exact version) — **DO NOT COPY CODE** directly; architectural reference only.
- **PhoneVR-Developers/PhoneVR**: GPL-3.0 — **DO NOT COPY CODE**; architectural reference only.

### F. Features Requiring Hardware Testing Before Final Claim / Expansion
1. **ARCore & 6DoF** on Infinix Note 50S 5G (X6870, MT6878, Android 16).
2. **ARCore Depth API** availability on exact device.
3. **Rear-camera passthrough + stereo rendering coexistence** (WebCamTexture vs ARCore camera background).
4. **Physical lens alignment** (current viewer reports ~10 cm lens distance, ~4 cm lens-to-screen, 61.3 mm reported IPD).
5. **Tracking prediction (`predictionMs`)** — keep default `0 ms` until latency is measured.
6. **USB tethering / RNDIS / ADB reverse** actual latency and throughput.
7. **MediaPipe hand tracking** FPS, accuracy, and thermals on MT6878.
8. **Sustained thermal throttling & 72 FPS target** under real headset enclosure.

---

## Prioritized Implementation Roadmap

1. **M1 — Repair Unity structure & compilation**: Move scripts into `Assets/PhoneVR/Scripts/`, fix all compile errors, add pure-C# `Shared/Protocol/ProtocolV1.cs`, add `WindowsHost.csproj`, add `AndroidManifest.xml`, add tagged session logger.
2. **M2 — Reliable stereoscopic rendering**: Implement split-screen stereo + barrel distortion shader + render scale control + eye textures.
3. **M3 — Viewer calibration & manual optical controls**: `ViewerProfile` (IPD, lens distance, distortion K1/K2, screen offset, eye-size) + persistence + QR profile URI parser.
4. **M4 — Improved gyro tracking**: Sensor fusion, recentering, drift damping, configurable prediction (default 0 ms).
5. **M5 — ARCore detection & gyro fallback**: Runtime capability check cleanly defaulting to 3DoF gyro until device confirms ARCore.
6. **M6 — Rear-camera passthrough & ownership**: Lifecycle-safe monocular rear camera manager with Android runtime permission handling (never accesses laptop camera).
7. **M7 — Repair USB & Wi-Fi networking**: Length-prefixed binary framing, real RTT heartbeat, sequence/duplicate rejection, connection health hysteresis, bounded reconnect.
8. **M8 — Shared media playback & Virtual Cinema**: Fixed `SharedMediaSession`, SRT subtitles, Virtual Cinema screen size/distance/aspect controls, mode switch preserving exact playback state.
9. **M9 — Real Room floating panels**: Gaze reticle, tap/pinch routing, move/resize/recenter/close panel controls.
10. **M10 — Hand tracking interface & MediaPipe readiness**: Clean hand landmark + gesture state machine with depth-invariant normalized pinch thresholds; clearly reports unavailable without plugin.
11. **M11 — Windows companion host**: Compilable .NET 8 host with interactive dashboard, pairing/auth token, media catalog, panel sync, connection diagnostics.
12. **M12 — Performance & thermal management**: Adaptive render scaling, frame-time monitor, Android thermal listener wrapper, graceful degradation.

---

## Constraints Enforced
- **Branch:** `integration-fixes` only (never modify `main`).
- **APK Restriction:** NO APK build, export, package, or Gradle APK task.
- **Camera Restriction:** Infinix phone rear camera ONLY. Laptop camera prohibited.
- **Truthfulness:** No fake RTT/packet loss, no fake NVENC/NVDEC, no unverified 6DoF/ARCore/hand-tracking claims.

---

## Verification Checkpoint - 2026-12-22

Actual results from the repair pass (see COMPLETION_REPORT.md and BUGS.md):

| Check | Result |
|---|---|
| Unity compile (Editor define set) | 0 errors (Unity 6000.7.1f1 bundled Roslyn) |
| Unity compile (UNITY_ANDROID define set) | 0 errors |
| WindowsHost build (net8.0) | 0 warnings, 0 errors |
| Protocol tests (Tests/ProtocolTests) | 21/21 pass |
| Unity batchmode | BLOCKED - Editor open on project (SAFE MODE, holds lock) |
| Android/Gradle build | BLOCKED by policy (no APK/AAB) |

Status against the 12 phases in this plan:

- Phase 1-3 (project structure, protocol, WindowsHost scaffold): COMPILE VERIFIED.
- Phase 4-5 (Unity runtime, stereo/IPD): PARTIALLY IMPLEMENTED. Distortion shader absent.
- Phase 6-8 (camera, networking, media): PARTIALLY IMPLEMENTED. RTT/loss NOT IMPLEMENTED; no device test.
- Phase 9-10 (panels, hand tracking): PARTIALLY IMPLEMENTED / PLACEHOLDER.
- Phase 11-12 (Windows host, performance): NOT IMPLEMENTED beyond scaffold / not measured.

The phases remain open until the items above are implemented and verified.
