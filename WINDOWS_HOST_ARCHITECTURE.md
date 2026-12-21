# Windows Host Architecture

## Purpose

The Windows application provides optional compute and content services. It is not the source of truth for immediate head tracking or final display response.

## Proposed services

- `HostService`: lifecycle, pairing, protocol negotiation, health monitoring.
- `MediaEngine`: optional video decode/playback services.
- `SceneEngine`: virtual cinema and environment assets.
- `PanelEngine`: panel content, metadata, and commands.
- `AssetManager`: transfer and cache scene/media assets.
- `Diagnostics`: logs and performance measurements, stored locally.

## Camera restriction

The host must not enumerate, open, capture, or process the laptop webcam. Do not add webcam permissions or camera-capture dependencies.

## Disconnect behavior

The host must tolerate client reconnects, duplicate messages, stale pose packets, and partial transfers. The phone must continue its essential local loop when the host is unavailable.

## Candidate implementation

C#/.NET is a reasonable Windows-native starting point. Evaluate Unity only if laptop-side 3D rendering or editor workflows justify it. FFmpeg and Windows Media Foundation are candidates for media handling, not predetermined requirements.

## Security

Bind local services to the intended network interface where possible. Pair devices explicitly. Do not expose unauthenticated control endpoints to public networks. Store pairing secrets securely and provide a reset/revoke path.
