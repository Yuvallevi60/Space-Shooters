# Space Shooters: project context for super-board

## What it is
A 2D mobile space shooter in Unity and C#. The player flies a ship, shoots waves of enemies, collects coins and power-ups, and spends coins on permanent upgrades between runs. Target: Android phones; a WebGL build is published on GitHub Pages (`gh-pages` branch).

## Stack
- Unity 6.3 LTS (6000.3.29f1), C#.
- Unity Test Framework is installed; EditMode tests live in `Assets/Tests/EditMode/`, PlayMode tests in `Assets/Tests/PlayMode/` (see the `testing-strategy` skill).
- Third-party: Joystick Pack and Clean Vector Icons (Unity Asset Store), TextMesh Pro.

## Layout
- `Assets/Scripts/`: game code. `Managers/` (GameManager, EventManager, DamageManager, SpawnManager, UIManager, SaveManager, PoolManager), `Enemy Related/`, `Drops/`, `Stats/`.
- `Assets/Scenes/`: `MainMenu`, `PlayScene`.
- `Assets/Prefabs/`, `Assets/Resources/` (Managers prefab created before the first scene), `Assets/Scriptable Objects/` (drops loot table).
- Saves: stats and upgrades as JSON files on the device. This is a learning project with no official release, so existing saves have no value: a change may break or reset them, and needs no migration.

## Assemblies
- `SpaceShooters` (`Assets/Scripts/SpaceShooters.asmdef`): all game code. References `Unity.TextMeshPro`, `UnityEngine.UI`, `JoystickPack`.
- `JoystickPack` (`Assets/Joystick Pack/Scripts/JoystickPack.asmdef`): the Joystick Pack runtime scripts (`Base/`, `Joysticks/`).
- `JoystickPack.Editor` (`Assets/Joystick Pack/Scripts/Editor/JoystickPack.Editor.asmdef`): Joystick Pack inspectors, Editor only.
- `SpaceShooters.Tests.EditMode` (`Assets/Tests/EditMode/`): EditMode tests, Editor only. References `SpaceShooters`, `UnityEngine.UI`, `Unity.TextMeshPro`, `JoystickPack`, `UnityEngine.TestRunner`, `UnityEditor.TestRunner`. Put new EditMode tests here.
- `SpaceShooters.Tests.PlayMode` (`Assets/Tests/PlayMode/`): PlayMode tests, all platforms. References `SpaceShooters`, `UnityEngine.UI`, `Unity.TextMeshPro`, `UnityEngine.TestRunner`, `UnityEditor.TestRunner`. A test file that needs `UnityEditor` is wrapped in `#if UNITY_EDITOR`. A test that plays a game in `PlayScene` derives from `PlaySceneTest`.

## How to check a change
- Compile, EditMode and PlayMode tests: `super-board-unity-verify.py` (in the main checkout, through the open Unity Editor; allow 10+ minutes if it has to start one).
- Game feel, balance, visuals and on-device behavior are the owner's call: give evidence, not a verdict.

## Out of scope for the board
- Adding or removing Asset Store packages.
