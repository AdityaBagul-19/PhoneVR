# VR Rendering and Display

## Goals

Deliver a stable stereo image in the physical viewer while keeping head response local to the phone.

## Rendering pipeline

1. Sample the latest local pose.
2. Update left and right eye view transforms.
3. Render local scene and available panel content.
4. Apply lens distortion correction calibrated to the actual viewer.
5. Submit frames to the Android display pipeline.

## Viewer calibration

Record:
- Lens diameter and focal length if known.
- Lens-to-screen distance.
- Lens center-to-center distance.
- Eye relief.
- Viewer field of view.
- Phone position and rotation.
- User IPD measurement method.

The project's reported IPD of 61.3 mm and earlier viewer measurements are starting observations, not a completed optical calibration. Do not finalize enclosure geometry until the user can see a single, comfortable image with each eye separately and both eyes together.

## Frame and latency metrics

Measure separately:
- Sensor-to-pose update.
- Pose-to-render submission.
- Render-to-display.
- Motion-to-photon estimate.
- Network round-trip and media transport delay.

Under 25 ms motion-to-photon is an ambitious target. Do not report it as achieved without a measurement method and test data.

## Reprojection

Local rotational reprojection may reduce apparent rotational lag if the rendering stack supports it. It does not fully correct translation, missing geometry, or passthrough camera parallax.

## Comfort safeguards

Start with seated testing and short sessions. Provide recentering. Avoid fast virtual camera movement. Stop if the user experiences eye strain, nausea, dizziness, or persistent double vision. Do not treat software IPD adjustment as a substitute for correct physical lens alignment.
