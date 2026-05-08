# Quest Hand-Tracking Transformation Prototype

This is a Unity starter package for an original Quest 3/3S hand-tracking VR transformation sandbox.

It includes:

- Modular form data with `Human`, `Fire Form`, `Speed Form`, and `Tank Form`
- Wrist-based form selection
- Hand gesture reading through Unity XR Hands
- Energy drain/recharge
- Fireball, dash, and heavy punch abilities
- Damageable training dummy
- Unity Editor scene builder for a simple `TransformationLab` test scene

This project intentionally uses original names and placeholder assets. Do not import Ben 10 characters, logos, sounds, UI designs, or trademarked terms into your game.

## Fast Start

1. Create a new Unity 6.3 LTS Universal 3D project.
2. Install the required XR packages from Unity Package Manager.
3. Copy this repository's `Assets` folder into that Unity project.
4. In Unity, click `Transformation Prototype > Create Starter Assets And Lab Scene`.
5. Open `Assets/Scenes/TransformationLab.unity`.
6. Press Play to test with keyboard fallback:
   - Hold `M` to show the wrist menu.
   - Tap `P` to cycle/select with pinch.
   - Tap `F` to confirm with fist.
   - In Fire Form, press and release `P` to shoot.

Full setup steps are in [Docs/UNITY_SETUP.md](Docs/UNITY_SETUP.md).
