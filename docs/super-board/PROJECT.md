# Space Shooters: project context for super-board

## What it is
A 2D mobile space shooter in Unity and C#. The player flies a ship, shoots waves of enemies, collects coins and power-ups, and spends coins on permanent upgrades between runs. Target: Android phones; a WebGL build is published on GitHub Pages (`gh-pages` branch).

## Stack
- Unity 6.3 LTS (6000.3.29f1), C#.
- Unity Test Framework is installed, but there are no tests and no assembly definitions yet (see the `testing-strategy` skill).
- Third-party: Joystick Pack and Clean Vector Icons (Unity Asset Store), TextMesh Pro.

## Layout
- `Assets/Scripts/`: game code. `Managers/` (GameManager, EventManager, DamageManager, SpawnManager, UIManager, SaveManager, PoolManager), `Enemy Related/`, `Drops/`, `Stats/`.
- `Assets/Scenes/`: `MainMenu`, `PlayScene`.
- `Assets/Prefabs/`, `Assets/Resources/` (Managers prefab created before the first scene), `Assets/Scriptable Objects/` (drops loot table).
- Saves: stats and upgrades as JSON files on the device.

## How to check a change
- Compile: `bash .claude/bin/unity-verify.sh` (Unity batchmode; allow 10+ minutes in a fresh worktree).
- Game feel, balance, visuals and on-device behavior are the owner's call: give evidence, not a verdict.

## Out of scope for the board
- Adding the first game `.asmdef` (owner decision).
- Renaming save-file keys without a migration.
- Adding or removing Asset Store packages.
