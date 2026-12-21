# Architecture and Product Decisions

Record decisions with status. Proposed decisions are not verified facts.

## DEC-001: Phone owns immediate tracking and display
- Status: Accepted
- Decision: Head pose updates and final display response remain local to the phone.
- Reason: Network round trips are too variable for the immediate head-tracking loop.

## DEC-002: Laptop camera is prohibited
- Status: Accepted
- Decision: Do not use or access the laptop camera.
- Reason: The phone rear camera is the intended camera for passthrough and camera-based tracking.

## DEC-003: Phone rear camera is the only camera source
- Status: Accepted
- Decision: Use the phone rear camera for passthrough and supported local vision tasks.
- Limitation: Single-camera passthrough is monocular, not true stereo.

## DEC-004: USB and Wi-Fi are both supported goals
- Status: Proposed, implementation unverified
- Decision: Provide both paths and choose based on measured health.
- Open issue: Determine supported USB networking path on Android and Windows.

## DEC-005: Shared media session across modes
- Status: Accepted
- Decision: Cinema and Real Room modes attach to one playback state.

## DEC-006: Local basic hand interaction
- Status: Proposed
- Decision: Basic gestures should run on the phone if feasible. Laptop inference is optional.

## DEC-007: No telemetry or cloud upload of sensing data
- Status: Accepted
- Decision: Camera, hand, room, and usage data stay local by default.

## DEC-008: Unity/ARCore/Cardboard stack
- Status: Unverified candidate
- Decision: Do not finalize until a compatibility spike proves camera, AR tracking, stereo rendering, and lifecycle coexistence.

## DEC-009: Performance target
- Status: Target only
- Decision: Under 25 ms motion-to-photon is an ambitious engineering target.
- Rule: Measure separately from network latency. Never claim achieved without evidence.
