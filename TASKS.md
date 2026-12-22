# PhoneVR Implementation Tasks

Status legend: `[x]` = done and evidenced, `[~]` = partial / compiles only,
`[ ]` = not done / blocked.

Verified 2026-12-22: Unity scripts compile (0 errors, Editor + Android define
sets), WindowsHost builds (0 warnings / 0 errors), protocol tests 21/21 pass.
Everything below marked `[~]` is compile-verified but not device-verified.

## M0: Repository and Environment

- [x] Inspect the existing repository
- [x] Read core documentation
- [x] Verify development tools (Unity 6000.7.1f1 present; .NET SDK via Unity bundle)
- [x] Establish project structure (11 scripts under `Assets/PhoneVR/Scripts/`)
- [x] Establish dependency versions (packages-lock.json resolved)
- [x] Create implementation task list
- [x] Real compilation evidence recorded (see COMPLETION_REPORT.md)

## M1: VR Foundation

- [x] Create the Android VR application source
- [~] Implement basic stereo rendering (two eye cameras, per-eye RenderTextures; no Cardboard XR session)
- [~] Implement viewer calibration (IPD + lens parameters stored; calibration flow not built)
- [x] Implement recentering (3DoF base rotation)
- [ ] Implement barrel distortion shader (NOT IMPLEMENTED)
- [ ] Verify display and lifecycle behavior (pending device test)

## M2: Tracking Foundation

- [x] Integrate gyroscope (3DoF orientation)
- [~] Integrate phone sensors (accelerometer flag exists but unused)
- [x] Implement local pose updates (orientation only)
- [x] Implement tracking states
- [ ] Implement 6DoF positional tracking (NOT IMPLEMENTED)
- [ ] ARCore integration (CheckARCoreAvailability returns false)
- [ ] Implement tracking-loss recovery (pending device test)

## M3: Camera Passthrough

- [~] Integrate phone rear camera (device selection + permission request code compiles, untested)
- [~] Implement passthrough (material binding helper; no render pass yet)
- [x] Enforce rear-camera-only / laptop camera prohibited
- [ ] Verify camera lifecycle (pending device test)
- [ ] Verify thermal behavior (pending device test)

## M4: Media Engine

- [~] Implement local video playback (VideoPlayer control API compiles; no device test)
- [x] Implement controls (play, pause, seek, volume, speed, looping)
- [x] Implement shared media state (single session, preserved across mode switch)
- [ ] Subtitle rendering (logs only)
- [ ] Verify playback continuity (pending device test)

## M5: Cinema Mode

- [~] Implement virtual theater (mode state exists; no environment scene content)
- [ ] Add video screen (no scene/prefab)
- [ ] Add controls UI
- [ ] Add settings UI
- [ ] Verify playback continuity across mode switches (pending test)

## M6: Real Room Mode

- [~] Implement passthrough environment (mode state exists; no overlay render pass)
- [~] Implement floating video panel (PanelManager creates panels from prefab; no prefab supplied)
- [~] Implement panel placement and movement (API exists; no input wiring)
- [~] Add resizing and selection (API exists; no input wiring)
- [x] Document monocular passthrough limitation

## M7: Networking

- [~] Implement USB communication (TCP over tethering code compiles; untested)
- [~] Implement Wi-Fi communication (TCP code compiles; untested)
- [x] Implement protocol (ProtocolV1, 48-byte header, 21/21 tests pass)
- [~] Implement connection manager (priority fallback; no health-based selection)
- [~] Implement reconnection (backoff loop exists; untested)
- [ ] Implement RTT / packet-loss measurement (NOT IMPLEMENTED; returns -1)
- [ ] Test disconnect behavior (pending device test)
- [ ] Test performance (pending device test)

## M8: Windows Host

- [x] Implement Windows host application (builds clean, 0 warnings)
- [~] Implement phone pairing (TCP listen/accept only; no handshake)
- [~] Implement media service (path validation only; no decoder)
- [x] Implement panel service (create/update/delete/select)
- [~] Implement virtual environment switching (Cinema / Real Room state)
- [x] Integrate networking (NetworkService compiles)
- [ ] Implement dashboard UI (minimal console status bar)
- [ ] Test disconnect behavior (pending)
- [ ] Test performance (pending)

## M9: Hand Tracking

- [ ] Implement local hand landmarks (PLACEHOLDER - handDetected always false)
- [~] Implement point and pinch gesture state machine (no detector input)
- [ ] Implement panel manipulation via gestures
- [ ] Add advanced gestures (pending test)

## M10: Integration and Optimization

- [~] Integrate all completed modules (compiles together)
- [x] Fix confirmed compile errors (BUG-001..BUG-015)
- [ ] Wire components into SampleScene (not done)
- [ ] Test disconnect behavior
- [ ] Test performance
- [ ] Test thermal behavior
- [x] Review privacy (no telemetry; local-only)
- [x] Update documentation
- [x] Update memory.md and handoff.md

## M11: Documentation Complete

- [x] Ensure all required Markdown files exist
- [x] Verify PRD matches technical architecture
- [x] Verify phone and laptop responsibilities are clearly separated
- [x] Verify laptop camera is never used
- [x] Verify phone rear camera handles passthrough
- [x] Verify USB and Wi-Fi architecture is documented
- [x] Verify both VR modes are fully specified
- [x] Verify playback continuity between modes is defined
- [x] Verify tracking and rendering responsibilities are clear
- [x] Verify performance targets are realistic
- [x] Verify hardware limitations are documented
- [x] Verify requirements have acceptance criteria
- [x] Verify no unresolved documentation errors are hidden
