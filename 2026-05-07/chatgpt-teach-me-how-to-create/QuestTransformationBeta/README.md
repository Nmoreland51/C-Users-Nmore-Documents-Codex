# Signal Breaker VR Simulation Prototype

This is a Unity 6.3 LTS prototype for an original transformation game called **Signal Breaker**. Desktop Play Mode is only a temporary test harness that simulates the future VR controls.

It includes:

- Modular form data with `Human` plus 10 test aliens: `Heatblast`, `XLR8`, `Four Arms`, `Diamondhead`, `Grey Matter`, `Upgrade`, `Stinkfly`, `Ripjaws`, `Ghostfreak`, and `Wildmutt`
- Keyboard-driven simulation of an Omnitrix-style transformation device
- XR Hands code preserved for the later VR control path
- Energy drain/recharge
- Fireball, dash, and heavy punch abilities
- A short beta mission with trials, waves, three enemy types, HUD, and victory state
- Unity Editor scene builders for the original lab and the bigger beta mission

This private fan prototype uses placeholder primitives and test form names only. Do not import copied Ben 10 models, logos, sounds, UI art, or other copyrighted assets into the project.

## Fast Start

1. Install Unity Hub.
2. Install Unity 6.3 LTS.
3. In Unity Hub, choose `Add project from disk`.
4. Select this folder: `QuestTransformationBeta`.
5. Let Unity import packages and compile scripts.
6. Click `Transformation Prototype > Create Beta Mission Scene`.
7. Open `Assets/Scenes/SignalBreakerBeta.unity`.
8. Press Play to test with keyboard fallback:
   - Hold `M` to simulate raising/viewing the Omnitrix-style transformation device.
   - Press `P` while holding `M` to cycle/select aliens.
   - Press `F` while holding `M` to confirm transformation.
   - Use `WASD` and mouse to move/look.
   - Press `F` while not holding `M` to use the active alien ability.
   - Heatblast `F`: shoot splash fireballs.
   - XLR8 `F`: dash.
   - Four Arms `F`: shockwave punch near shields/barriers.
   - Left click also works as an optional ability input, but is not required.

Full setup steps are in [Docs/UNITY_SETUP.md](Docs/UNITY_SETUP.md).

## Roadmap

- Phase 1: desktop VR-simulation harness with movement, forms, combat, mission, and placeholder arena.
- Phase 2: models, scenes, gameplay polish, UI polish, and better enemy encounters.
- Phase 3: VR conversion with Quest/OpenXR hand tracking re-enabled.
