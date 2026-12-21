# Implementation Plan

Only check tasks after implementation and evidence-backed testing.

## Phase 0: Setup
- [ ] Inspect repository and preserve existing files.
- [ ] Record development tool versions.
- [ ] Establish Android build/install workflow.
- [ ] Establish Windows host build workflow.
- [ ] Read `memory.md` and `handoff.md` before work.

## Phase 1: Viewer proof
- [ ] Build minimal stereo scene.
- [ ] Test left/right eye alignment.
- [ ] Test recenter.
- [ ] Record viewer optical measurements and comfort.

## Phase 2: Phone tracking
- [ ] Verify sensor availability.
- [ ] Verify ARCore support and required feature availability.
- [ ] Implement local pose and tracking states.
- [ ] Test loss and recovery.

## Phase 3: Camera proof
- [ ] Request phone rear-camera permission.
- [ ] Display passthrough.
- [ ] Confirm viewer does not block camera.
- [ ] Confirm no laptop camera usage.
- [ ] Record delay, heat, and comfort.

## Phase 4: Media
- [ ] Play local video.
- [ ] Add playback controls.
- [ ] Implement shared media session.
- [ ] Verify playback position across mode switch.

## Phase 5: Modes and panels
- [ ] Build Cinema Mode.
- [ ] Build Real Room Mode with one panel.
- [ ] Add panel select/move/resize.
- [ ] Add graceful tracking-loss behavior.

## Phase 6: Host connectivity
- [ ] Define protocol version and message schema.
- [ ] Test USB communication.
- [ ] Test Wi-Fi communication.
- [ ] Implement link health and reconnect.
- [ ] Test laptop-disconnect fallback.

## Phase 7: Hand tracking
- [ ] Benchmark on-device model.
- [ ] Implement point and pinch.
- [ ] Add grab/move and resize.
- [ ] Test confidence loss and neutral-state recovery.

## Phase 8: Validation
- [ ] Run `TESTING_AND_QA.md`.
- [ ] Review privacy and permissions.
- [ ] Record performance and thermal measurements.
- [ ] Update `memory.md` and `handoff.md`.
