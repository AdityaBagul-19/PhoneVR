# Risks and Limitations

| Risk | Impact | Mitigation |
|---|---|---|
| Viewer optics misaligned | Double vision and eye strain | Calibrate lens centers, IPD, eye relief, and phone position before extended use. |
| Monocular passthrough | No true stereo depth; discomfort risk | Clearly label limitation; seated short tests; evaluate alternatives later. |
| Camera/AR/VR resource conflict | Camera or tracking failure | One camera owner and early compatibility spike. |
| ARCore unsupported or limited | No reliable room pose | Verify exact model; provide non-AR fallback or stop feature scope. |
| Hand tracking too expensive | Heat, dropped frames, battery drain | Local benchmark; reduce rate; make gesture feature optional. |
| Remote rendering latency | Motion discomfort | Keep pose and final composition local; prefer local geometry/assets. |
| USB networking complexity | Link not available | Prototype multiple supported paths; keep Wi-Fi fallback. |
| Thermal throttling | Performance degrades during use | Monitor thermal state and reduce optional workloads. |
| Camera-to-eye delay/offset | Passthrough discomfort | Calibrate and measure; avoid long sessions until acceptable. |
| Laptop disconnect | Feature interruption | Local head tracking and essential controls continue. |
| Over-scoped MVP | Delayed delivery | Prove optics, camera, tracking, and one video panel in sequence. |

## Hard limitations

- One rear camera does not create true stereoscopic passthrough.
- ARCore support does not guarantee Depth API support.
- A laptop cannot remove the phone's camera, display, and thermal constraints.
- Reprojection cannot fully correct translational errors or missing geometry.
- Under 25 ms motion-to-photon is an ambitious target, not a promise.
