# Technical Architecture

## Status

Candidate architecture. Select final libraries only after a compatibility prototype.

## Android client

Potential components:
- Kotlin for Android lifecycle, permissions, services, and platform integration.
- Unity for 3D scene, UI, and stereo rendering if the required XR and camera stack is proven compatible.
- ARCore for pose tracking if the exact phone is supported and the required APIs work.
- MediaPipe or another on-device model for hand landmarks only after device performance testing.
- Android Camera2/CameraX or Unity camera integration, but avoid competing camera owners.

Do not assume Google Cardboard XR Plugin and AR Foundation can be combined with the chosen camera pipeline without integration work. Build isolated proof-of-concept projects first.

## Windows host

Candidate components:
- C#/.NET host service or desktop application.
- Unity or another rendering engine for laptop-side content if remote rendering is selected.
- FFmpeg or Windows Media Foundation for media pipeline evaluation.
- NVIDIA hardware acceleration only where codec, driver, and API support are verified.
- SQLite or structured local files for host-side settings where persistence is needed.

Do not introduce Rust or multiple frameworks in the first prototype without a demonstrated need.

## Rendering model

Preferred starting model: local phone compositor with laptop-supplied content and assets. A full remote-rendered stereo video stream may be evaluated later, but it adds encoding, network, decoding, and display latency.

The phone should use latest local head pose for view updates. Rotational timewarp/reprojection may help where supported, but cannot fully correct translation, disocclusion, or missing geometry.

## Camera and tracking ownership

The phone rear camera is the sole camera source. Establish one explicit owner for camera acquisition. If ARCore owns the camera texture, use its supported camera background path rather than opening the same camera independently without validation.

Laptop camera access is prohibited.

## Media

Start with local downloaded video. Test supported codecs and hardware decode on the phone and laptop separately. The shared media session should be independent of display mode.

## Dependency policy

- Pin exact versions after successful compatibility testing.
- Record SDK, plugin, Unity, Android Gradle Plugin, and model versions in `docs/decisions.md`.
- Avoid adding analytics, advertising, cloud sync, or telemetry dependencies.
- Review Android manifest permissions after every dependency change.
