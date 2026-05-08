# Unity Setup Guide

## 1. Create The Unity Project

Use Unity Hub:

1. Install **Unity 6.3 LTS**.
2. Include **Android Build Support** during installation.
3. Create a new project with the **Universal 3D** template.

## 2. Install Required Packages

Open `Window > Package Manager` and install:

- `XR Plug-in Management`
- `OpenXR Plugin`
- `XR Hands`
- `Unity OpenXR: Meta`

Then open `Edit > Project Settings`:

1. Go to `XR Plug-in Management`.
2. Select the Android tab.
3. Enable `OpenXR`.
4. In OpenXR feature groups, enable the Meta Quest feature group.
5. Enable hand tracking features for Quest.

Use `Project Settings > XR Plug-in Management > Project Validation` and fix all Android warnings Unity reports.

## 3. Import This Starter Package

Copy this package's `Assets` folder into the root of your Unity project after the XR packages are installed. This avoids compile errors from missing `UnityEngine.XR.Hands` references.

## 4. Create The Starter Lab

After scripts compile:

1. Click `Transformation Prototype > Create Starter Assets And Lab Scene`.
2. Open `Assets/Scenes/TransformationLab.unity`.
3. Press Play.

The generated scene contains:

- A simple lab room
- Training dummy
- Fire, Speed, and Tank form assets
- Fireball, dash, and heavy punch ability prefabs
- Wrist form menu
- Energy bar
- Temporary editor hand visuals
- Simple XR hand joint visualizer

## 5. Editor Test Controls

These fallback keys let you test the loop before deploying to Quest:

- Hold `M`: show wrist menu
- Tap `P`: pinch/cycle menu option
- Tap `F`: close fist/confirm selected form
- Fire Form: press and release `P` to shoot a fireball
- Speed Form: press and release `P` to dash
- Tank Form: tap `F` near the dummy to heavy punch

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

If the wrist menu appears backwards:

- Adjust `Palm Facing Camera Dot` on `HandGestureReader`.
- Adjust `Wrist Offset` on `WristFormMenu`.

If fireballs shoot in the wrong direction:

- Confirm the right hand index and palm joints are tracking.
- As a fallback, the ability uses the camera forward direction.
