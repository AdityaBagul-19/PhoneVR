# UI and UX Specification

## Experience principles

- Simple controls that remain readable in a headset.
- Avoid precise gestures as the only control path.
- Make selected panel and tracking state obvious.
- Minimize unexpected movement.
- Provide recenter and a safe exit path.

## Main navigation

- Cinema Mode.
- Real Room Mode.
- Media library.
- Connection status.
- Settings.
- Recenter.
- Help and comfort guidance.

## Cinema Mode

Show the video screen, playback controls, subtitle controls, volume, and return-to-mode control. Theater environment should be visually calm and should not move unexpectedly.

## Real Room Mode

Show the rear-camera passthrough with one panel initially. Clearly indicate when camera access is active. Provide panel selection, move, resize, and close controls.

## Mode transition

Preserve media state. Show a short transition indicator if the scene must reload. Panel layout should remain movable. Do not permanently lock positions.

## Feedback

- Pointing: cursor or highlight.
- Selection: visible selected state.
- Grab: clear attached/moving state.
- Resize: visible bounds.
- Tracking lost: pause spatial input and show a concise status.
- Disconnected: show laptop connection state without blocking local controls.

## Accessibility and comfort

Provide non-gesture controls during development. Use readable text, contrast, and stable layouts. Avoid rapid movement and excessive peripheral animation.
