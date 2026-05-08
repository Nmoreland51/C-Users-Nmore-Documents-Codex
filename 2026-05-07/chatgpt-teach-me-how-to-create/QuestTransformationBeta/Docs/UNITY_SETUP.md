# Unity Setup Guide

## 1. Install Unity For Desktop VR-Simulation Testing

Use Unity Hub:

1. Install **Unity 6.3 LTS**.
2. Android Build Support is optional for now; install it later when you return to Quest/VR builds.
3. In Unity Hub, choose `Add project from disk`.
4. Select the `QuestTransformationBeta` folder.

## 2. Install Required Packages

The project includes `Packages/manifest.json`, so Unity should resolve these packages automatically. If anything is missing, open `Window > Package Manager` and install:

- `Universal RP`
- `Unity UI`
- `XR Plug-in Management`
- `OpenXR Plugin`
- `XR Hands`
- `Unity OpenXR: Meta`

For Phase 1 desktop simulation testing, you do not need to configure XR settings. When Phase 3 VR conversion starts, open `Edit > Project Settings`:

1. Go to `XR Plug-in Management`.
2. Select the Android tab.
3. Enable `OpenXR`.
4. In OpenXR feature groups, enable the Meta Quest feature group.
5. Enable hand tracking features for Quest.

Use `Project Settings > XR Plug-in Management > Project Validation` and fix all Android warnings Unity reports.

## 3. Create The Beta Scene

After scripts compile:

1. Click `Transformation Prototype > Create Beta Mission Scene`.
2. Open `Assets/Scenes/SignalBreakerBeta.unity`.
3. Press Play.

The generated scene contains:

- A short mission called `Signal Breaker`
- 10 alien form assets: Heatblast, XLR8, Four Arms, Diamondhead, Grey Matter, Upgrade, Stinkfly, Ripjaws, Ghostfreak, and Wildmutt
- Flying drone, shield bot, and heavy bot enemy prefabs
- Fireball, dash, shockwave punch, shard, scan, hack, goo, bite, phase, and leap/claw ability prefabs
- Wrist form menu
- Screen HUD
- Wave spawners
- XLR8 gates
- Four Arms shield barrier
- Victory portal
- Temporary editor hand visuals
- Simple XR hand joint visualizer

## 4. Editor Test Controls

These keys simulate the future VR interactions during Phase 1:

- Hold `M`: simulate raising/viewing the transformation device
- Press `P` while holding `M`: cycle/select form
- Press `F` while holding `M`: confirm selected form
- `WASD`: move
- Mouse: look
- Press `F` while not holding `M`: use the active form ability
- Heatblast `F`: shoot a splash fireball
- XLR8 `F`: dash
- Four Arms `F`: shockwave punch near shield bots or barriers
- Left click also works as an optional ability input, but is not required

## 5. Development Roadmap

- Phase 1: desktop test harness that simulates VR gameplay.
- Phase 2: Build models, scenes, gameplay, UI polish, and better combat encounters.
- Phase 3: Convert to VR by wiring the same systems to Quest/OpenXR hand tracking.

## 6. Quest Hand Tracking Setup

On the Quest headset:

1. Enable Developer Mode through the Meta mobile app.
2. Enable hand tracking in headset settings.
3. Connect the headset to your PC.
4. In Unity, switch build platform to Android.
5. Use `Build And Run`.

For the real XR rig, keep the generated scripts but move them onto your XR Origin:

- Put `HandGestureReader`, `EnergyPool`, `TransformationManager`, and `WristFormMenu` on the XR Origin or a child manager object.
- Assign the XR camera to `Camera Transform`.
- Assign real left/right hand anchors to the VFX anchor fields.
- Assign the generated form assets to `TransformationManager` and `WristFormMenu`.

## 7. Common Beginner Fixes

If scripts do not compile:

- Confirm `XR Hands` is installed.
- Confirm `OpenXR Plugin` is installed.
- Confirm your project is using Unity 6.x.

If hands do not appear on Quest:

- Confirm hand tracking is enabled in headset settings.
- Build to the headset instead of relying only on Link.
- Re-run Unity project validation and fix Android warnings.

If the transformation menu appears in an awkward place:

- Adjust `Palm Facing Camera Dot` on `HandGestureReader`.
- Adjust `Wrist Offset` on `WristFormMenu`.

If fireballs shoot in the wrong direction:

- Confirm the right hand index and palm joints are tracking.
- As a fallback, the ability uses the camera forward direction.

If the beta scene is missing:

- Re-run `Transformation Prototype > Create Beta Mission Scene`.
- Check the Console for compile errors before trying to generate the scene.
