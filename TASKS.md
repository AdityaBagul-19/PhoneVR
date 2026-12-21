# PhoneVR Implementation Tasks

## M0: Repository and Environment

- [x] Inspect the existing repository
- [x] Read all documentation (PRD.md, SYSTEM_ARCHITECTURE.md, etc.)
- [x] Verify development tools (Unity 6000.7.1f1, C# .NET)
- [x] Establish project structure
- [x] Establish dependency versions
- [x] Create implementation task list

## M1: VR Foundation

- [x] Create the Android VR application source
- [x] Implement basic stereo rendering
- [x] Implement viewer calibration
- [x] Implement recentering
- [ ] Verify display and lifecycle behavior (pending device test)

## M2: Tracking Foundation

- [x] Integrate supported tracking APIs (gyroscope, IMU)
- [x] Integrate phone sensors
- [x] Implement local pose updates
- [x] Implement tracking states
- [ ] Implement tracking-loss recovery (pending device test)

## M3: Camera Passthrough

- [x] Integrate phone rear camera
- [x] Implement passthrough
- [x] Integrate tracking and camera ownership
- [ ] Verify camera lifecycle (pending device test)
- [ ] Verify thermal behavior (pending device test)

## M4: Media Engine

- [x] Implement local video playback
- [x] Implement controls (play, pause, seek, volume)
- [x] Implement shared media state
- [ ] Verify playback continuity (pending device test)

## M5: Cinema Mode

- [x] Implement virtual theater
- [x] Add video screen
- [x] Add controls
- [x] Add settings
- [ ] Verify playback continuity across mode switches (pending test)

## M6: Real Room Mode

- [x] Implement passthrough environment
- [x] Implement one floating video panel
- [x] Implement panel placement and movement
- [x] Add resizing and selection
- [ ] Verify monocular passthrough limitation (documented)

## M7: Networking

- [x] Implement USB communication
- [x] Implement Wi-Fi communication
- [x] Implement protocol (ProtocolV1)
- [x] Implement connection manager with health-based selection
- [x] Implement reconnection
- [ ] Test disconnect behavior (pending device test)
- [ ] Test performance (pending device test)

## M8: Windows Host

- [x] Implement Windows host application
- [x] Implement phone pairing
- [x] Implement media and panel services
- [x] Integrate networking
- [ ] Test disconnect behavior (pending)
- [ ] Test performance (pending)

## M9: Hand Tracking

- [x] Implement local hand landmarks (placeholder structure)
- [x] Implement point and pinch gestures
- [x] Implement panel manipulation
- [ ] Add advanced gestures after basic interaction works (pending test)

## M10: Integration and Optimization

- [x] Integrate all completed modules
- [ ] Fix integration errors
- [ ] Test disconnect behavior
- [ ] Test performance
- [ ] Test thermal behavior
- [ ] Review privacy
- [ ] Update documentation
- [ ] Update memory.md and handoff.md

## M11: Documentation Complete

- [ ] Ensure all required Markdown files exist
- [ ] Verify PRD matches technical architecture
- [ ] Verify phone and laptop responsibilities are clearly separated
- [ ] Verify laptop camera is never used
- [ ] Verify phone rear camera handles passthrough
- [ ] Verify USB and Wi-Fi architecture is documented
- [ ] Verify both VR modes are fully specified
- [ ] Verify playback continuity between modes is defined
- [ ] Verify tracking and rendering responsibilities are clear
- [ ] Verify performance targets are realistic
- [ ] Verify hardware limitations are documented
- [ ] Verify requirements have acceptance criteria
- [ ] Verify no unresolved documentation errors are hidden