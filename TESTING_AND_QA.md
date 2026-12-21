# Testing and Quality Assurance

## Test policy

No test is considered passed until its result, device, build, date, and evidence are recorded. Do not mark unrun tests as passed.

## Test phases

### T0: Build and install
- Android build succeeds.
- App installs and launches on the Infinix Note 50S 5G.
- Record Android version, app version, Unity/SDK/plugin versions.

### T1: Viewer optics
- Left eye image is independently visible.
- Right eye image is independently visible.
- Both eyes produce one fused image without persistent double vision.
- Recenter works.
- Stop immediately if eye strain or dizziness occurs.

### T2: Stereo and head response
- Stereo view is correct.
- Head movement updates locally.
- No laptop connection is needed for head response.

### T3: Camera passthrough
- Phone rear camera permission works.
- Viewer does not obstruct camera.
- Passthrough appears and releases correctly.
- Delay, alignment, heat, and comfort are recorded.
- Laptop camera is not accessed.

### T4: Tracking
- AR tracking availability is verified.
- Tracking state is exposed.
- Tracking loss pauses interaction.
- Recovery does not jump panel positions.

### T5: Media
- Local video plays.
- Play, pause, seek, volume, and subtitles are tested where supported.
- Mode switching preserves playback position.

### T6: Networking
- USB path tested independently.
- Wi-Fi path tested independently.
- RTT, jitter, packet loss, and throughput recorded.
- Link failure and reconnection tested.
- Duplicate/stale packets rejected.

### T7: Hand tracking
- Point and pinch tested.
- Low confidence disables input.
- Hand loss freezes panel transform.
- Basic controls work without laptop inference.

### T8: Privacy
- Inspect manifest and permissions.
- Inspect dependencies and network activity.
- Confirm no camera, hand, room, or usage data upload.
- Confirm laptop camera is never accessed.

## Bug template

### BUG-XXX: Title
- Status: Open / Investigating / Fixed / Blocked
- Date:
- Device/build:
- Phase:
- Steps:
- Expected:
- Actual:
- Logs/evidence:
- Root cause:
- Fix:
- Retest result:

## Exit criteria

A milestone exits only when all Must requirements for that milestone pass or are explicitly blocked with evidence and an approved workaround.
