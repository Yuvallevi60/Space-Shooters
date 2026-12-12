# Space Shooters: project context for super-board

## What it is
A 2D mobile space shooter in Unity and C#. The player flies a ship, shoots waves of enemies, collects coins and power-ups, and spends coins on permanent upgrades between runs. Target: Android phones; a WebGL build is published on GitHub Pages (`gh-pages` branch).

## Stack
- Unity 6.3 LTS (6000.3.29f1), C#.
- Unity Test Framework is installed; EditMode tests live in `Assets/Tests/EditMode/` (see the `testing-strategy` skill).
- Third-party: Joystick Pack and Clean Vector Icons (Unity Asset Store), TextMesh Pro.

## Layout
- `Assets/Scripts/`: game code. `Managers/` (GameManager, EventManager, DamageManager, SpawnManager, UIManager, SaveManager, PoolManager), `Enemy Related/`, `Drops/`, `Stats/`.
- `Assets/Scenes/`: `MainMenu`, `PlayScene`.
- `Assets/Prefabs/`, `Assets/Resources/` (Managers prefab created before the first scene), `Assets/Scriptable Objects/` (drops loot table).
- Saves: stats and upgrades as JSON files on the device.

## Assemblies
- `SpaceShooters` (`Assets/Scripts/SpaceShooters.asmdef`): all game code. References `Unity.TextMeshPro`, `UnityEngine.UI`, `JoystickPack`.
- `JoystickPack` (`Assets/Joystick Pack/Scripts/JoystickPack.asmdef`): the Joystick Pack runtime scripts (`Base/`, `Joysticks/`).
- `JoystickPack.Editor` (`Assets/Joystick Pack/Scripts/Editor/JoystickPack.Editor.asmdef`): Joystick Pack inspectors, Editor only.
- `SpaceShooters.Tests.EditMode` (`Assets/Tests/EditMode/`): EditMode tests, references `SpaceShooters`. Put new EditMode tests here.
- PlayMode tests: no assembly yet. A card that needs one adds `Assets/Tests/PlayMode/` with its own `.asmdef` referencing `SpaceShooters`.

## How to check a change
- Compile and EditMode tests: `super-board-unity-verify.py` (in the main checkout, through the open Unity Editor; allow 10+ minutes if it has to start one).
- Game feel, balance, visuals and on-device behavior are the owner's call: give evidence, not a verdict.

## Out of scope for the board
- Renaming save-file keys without a migration.
- Adding or removing Asset Store packages.
