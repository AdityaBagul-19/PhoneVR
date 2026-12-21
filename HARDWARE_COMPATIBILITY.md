# Hardware Compatibility

## Target phone

Infinix Note 50S 5G X6870. Owner-reported Android 16, 8 GB RAM, and MT6878 hardware identifier.

## Target laptop

Acer Aspire 5 A515-57G, Intel Core i5 12th Generation, NVIDIA RTX 2050 4 GB VRAM, 16 GB RAM, Windows.

## Compatibility status

No compatibility result is considered verified by this document. The exact phone model and firmware must be tested.

| Capability | Status | Required verification |
|---|---|---|
| Android app install | Unverified in this project | Build and install APK. |
| Cardboard stereo | Unverified | Run official/sample viewer scene and inspect optics. |
| ARCore pose tracking | Unverified | Check official supported-device listing and on-device availability. |
| ARCore Depth API | Unverified | Check exact device/API availability separately. |
| Rear-camera passthrough | Unverified | Prototype camera pipeline through physical viewer. |
| Camera + AR + VR coexistence | High-risk unknown | Integration spike with one camera owner. |
| On-device hand tracking | Unverified | Benchmark sustained inference and thermal load. |
| USB networking | Unverified | Test supported Android/Windows path. |
| Wi-Fi networking | Unverified | Test local network transport. |
| Laptop GPU media/rendering | Unverified | Verify codec/API/driver support. |

## Optical observations

Owner-reported:
- Phone with cover: 168 x 78 x 8 mm.
- Phone without cover: 160 x 74 x 7 mm.
- Reported IPD: 61.3 mm.
- Earlier viewer measurements: lens center distance about 10 cm and lens-to-screen distance about 4 cm.
- Existing viewer caused left/right alignment problems, double image, and strain.

These are preliminary observations. Re-measure using a repeatable method before final mechanical design.

## Required device test record

Record date, phone model, firmware, app build, viewer design, lens details, ambient temperature, battery state, session length, measured frame time, thermal state, and observed comfort.
