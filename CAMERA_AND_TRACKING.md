# Camera and Tracking

## Camera policy

The phone rear camera is the only camera in the system. The laptop camera must never be used.

## Passthrough

- Rear-camera image is shown in Real Room Mode.
- Camera permission is requested when needed.
- Camera access is released when no longer needed.
- Camera alignment and obstruction are checked with the physical viewer.
- The image is monocular. Showing it to both eyes does not create stereo depth.
- Camera-to-eye offset, lens geometry, rolling shutter, and capture/display delay may cause discomfort.

## Room tracking

ARCore is a candidate for visual-inertial pose tracking. Exact device support and required feature support must be verified from official compatibility information and on-device tests. Do not claim support solely from the chipset or Android version.

Depth API support is a separate capability and must be verified independently. ARCore pose tracking does not imply depth sensing.

## Camera ownership

Prefer one camera owner. If ARCore owns the camera texture, use the supported camera background path. Do not run a second independent camera pipeline concurrently unless the exact integration is proven stable.

## Tracking states

Represent at least:
- `NOT_INITIALIZED`
- `TRACKING`
- `LIMITED`
- `LOST`
- `PERMISSION_DENIED`
- `CAMERA_UNAVAILABLE`

When tracking is lost, pause spatial manipulation and freeze panel transforms. Resume only after tracking is valid and stable.

## Privacy

Process camera frames locally. Do not upload frames or derived room maps. Any future opt-in camera streaming requires explicit user consent and a separate documented design review.
