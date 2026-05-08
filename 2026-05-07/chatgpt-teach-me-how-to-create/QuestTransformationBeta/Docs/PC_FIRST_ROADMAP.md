# Desktop VR-Simulation Roadmap

## Phase 1: Desktop Test Harness

Use Unity Play Mode to simulate the future VR interactions.

- `WASD`: move
- Mouse: look
- Hold `M`: simulate raising/viewing the transformation device
- `P` while holding `M`: cycle/select form
- `F` while holding `M`: confirm transformation
- `F` while not holding `M`: active form ability
- Left click: optional ability input, not required

Goal: make the transformation arena fun before spending time on hardware-specific VR interaction.

## Phase 2: Models, Scenes, Gameplay

Improve the desktop simulation build with:

- Better player placeholder/model
- Better enemy models
- A small city/lab map
- Stronger mission pacing
- Better UI readability
- More satisfying ability VFX
- Combat tuning

Goal: get the game loop working with real content.

## Phase 3: VR Conversion

Re-enable the future VR path already preserved in the project:

- Quest/OpenXR setup
- XR Hands tracking
- Transformation menu mapped back to hand/wrist interaction
- Hand VFX anchors mapped to tracked hand transforms
- VR comfort and performance pass

Goal: convert the desktop-tested VR simulation into a headset version without rebuilding the game systems.
