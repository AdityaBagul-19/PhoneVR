# Security and Privacy

## Data policy

By default, these remain on the phone:
- Rear-camera frames.
- Hand landmarks and gesture data.
- Room maps and spatial anchors.
- User activity and app usage.
- Local panel layout and preferences.

No analytics, advertising SDKs, accounts, cloud sync, or telemetry are required for the MVP.

## Network use

Local phone-to-laptop communication is for the user's paired devices. Browser panels or online media may connect to services the user deliberately opens. Clearly distinguish those content connections from PhoneVR telemetry.

## Camera restriction

Only the phone rear camera may be used. Laptop camera access is prohibited.

## Pairing and transport

Require explicit pairing. Authenticate host/client sessions. Use encrypted transport where supported. Do not expose unauthenticated control endpoints to public networks.

## Permissions

Request camera and media permissions only when needed. Explain why they are needed. Handle denial gracefully.

## Dependency review

Review manifests, transitive dependencies, SDK behavior, and network requests. Remove unwanted telemetry and verify the final Android manifest.


---

# Networking Architecture

## Goals

Support USB and Wi-Fi links between the phone and Windows host, with health-based path selection and recovery.

## Traffic classes

| Traffic | Suggested transport | Reliability |
|---|---|---|
| Latest pose/hand state | UDP | Latest packet wins; stale packets discarded. |
| Control commands | WebSocket/TCP or reliable channel | Ordered and acknowledged. |
| Session metadata | WebSocket/TCP | Reliable. |
| Video/media stream | WebRTC or validated media transport | Adaptive; measure end-to-end latency. |
| Large assets | Reliable transfer | Resumable and integrity checked. |

These are candidate choices. Benchmark on the actual devices before committing.

## USB

USB does not automatically mean a low-latency IP link. Evaluate supported Android USB networking, tethering, and development-only ADB forwarding. ADB forwarding is useful for development but should not be treated as the final user-facing transport without an explicit product decision.

## Wi-Fi

Use local-network discovery or explicit pairing. Handle changing IP addresses, sleep/wake, access point changes, and firewall behavior. Do not require internet access for local phone-to-laptop communication.

## Link manager

Measure:
- Round-trip time.
- Jitter.
- Packet loss.
- Throughput.
- Link availability.

Choose the healthier path using measured values and hysteresis to avoid rapid switching. During migration, use sequence numbers and timestamps. If duplicate sending is used temporarily, reject duplicate or stale packets at the receiver.

## Protocol requirements

Every message should include:
- Protocol version.
- Message type.
- Session identifier.
- Sequence number.
- Sender timestamp.
- Payload length or framing.
- Optional acknowledgement/correlation ID.

Pose messages should be timestamped and treated as replaceable state, not an event log.

## Failure handling

Reconnect with bounded backoff. Expose connection state to the UI. A transport failure must not block the phone's rendering or local input thread.

## Security

Pairing must be explicit. Use authenticated sessions. Avoid sending camera frames, hand landmarks, room maps, or analytics by default. Encrypt network traffic where supported by the selected transport.
