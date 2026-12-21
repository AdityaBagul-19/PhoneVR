# Performance Requirements

## Measurement policy

All performance values are targets until measured on the actual phone, viewer, and laptop. Record methodology, device temperature, battery state, build version, and test duration.

## Initial targets

| Metric | Initial target | Status |
|---|---:|---|
| Motion-to-photon | Under 25 ms aspirational | Unverified |
| Display refresh | Use stable native supported refresh rate | Measure |
| Local head pose response | No laptop round trip | Architecture requirement |
| Network RTT | Measure USB and Wi-Fi independently | Unverified |
| Frame stability | Avoid sustained missed-frame bursts | Define after baseline |
| Thermal | No unsafe sustained overheating | Test required |
| Battery | Record drain per 15-minute test | Test required |

Do not confuse network latency with motion-to-photon latency. They are different measurements.

## Optimization order

1. Keep head tracking and final display local.
2. Reduce unnecessary camera copies and format conversions.
3. Use hardware decode where verified.
4. Limit expensive scene effects.
5. Reduce optional hand inference frequency under thermal load.
6. Use adaptive resolution/quality only with measured thresholds.
7. Avoid streaming raw camera frames to the laptop by default.

## Reporting

Never report an achieved target without repeatable test evidence. Keep baseline and optimized measurements.
