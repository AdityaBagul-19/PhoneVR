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
