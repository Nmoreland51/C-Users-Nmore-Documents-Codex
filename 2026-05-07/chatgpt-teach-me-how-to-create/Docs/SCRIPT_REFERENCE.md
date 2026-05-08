# Script Reference

## FormData

Create form assets with:

`Assets > Create > Transformation Prototype > Form Data`

Each form controls:

- Name
- Color
- Max health
- Move speed multiplier
- Energy drain
- Hand VFX prefab
- Ability prefab

## TransformationManager

Owns the current form. It:

- Starts in `HumanForm`
- Switches forms through `TransformTo(FormData form)`
- Returns to human when energy empties
- Instantiates the active form's ability prefab
- Applies color and hand VFX

## HandGestureReader

Reads Unity XR Hands joints. It exposes:

- `IsLeftPalmFacingPlayer`
- `IsRightPinching`
- `WasPinchStarted`
- `WasPinchReleased`
- `IsFistClosed`
- `WasFistClosed`

## SimpleHandVisualizer

Draws small spheres on key XR hand joints. Use this as a beginner-friendly debug visualizer before replacing it with polished Meta hand meshes.

## WristFormMenu

Shows the form selector near the left wrist.

Default behavior:

- Left palm facing player opens menu.
- Right pinch cycles forms.
- Right fist confirms transformation.

## Abilities

All abilities inherit from `AbilityBase`.

Current prototype abilities:

- `FireballAbility`: pinch-release shoots projectile.
- `DashAbility`: pinch-release moves the player root forward.
- `HeavyPunchAbility`: fist damages nearby `Damageable` targets.

## Combat

`Damageable` handles health and hit flashes.

`ProjectileDamage` damages anything with `Damageable`.

`TrainingDummy` resets itself after defeat.
