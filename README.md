# Space Shooters

A 2D mobile space shooter made in Unity and C#, built solo in 2024.

You fly a spaceship, shoot down waves of enemies, collect coins and power-ups, and spend your coins on permanent upgrades between runs.

**▶ [Play in your browser](https://yuvallevi60.github.io/Space-Shooters/)** (WebGL build, no install needed. On a computer: click and drag to use the joystick, or move with WASD/arrow keys, and shoot with the crosshair button or Space.)

![Gameplay](docs/screenshots/gameplay.png)

## Features

- **Enemies**: chickens, owls and seagulls with different behaviors. Some move down the screen, some chase the player, some rotate, and some shoot back.
- **Drops and loot table**: enemies drop coins, hearts (heal), a magnet (pulls coins to you) and a shield. Drop chances come from a loot table stored as a ScriptableObject.
- **Upgrades**: spend coins to level up Strength, Defense, Max Health and Heal Rate.
- **Stats**: games played, best score, total coins and spent coins.
- **Settings**: joystick type and speed, enemy spawn rate and world scale.
- **Save system**: stats and upgrades are saved to JSON files on the device.
- **Game architecture**: separate managers for game flow, events, damage, spawning, UI and saving.
- **Polish**: damage popups, explosion and hit particle effects, a health bar and a pause menu.

## Screenshots

| Main menu | Upgrades |
|---|---|
| ![Main menu](docs/screenshots/main-menu.png) | ![Upgrades](docs/screenshots/upgrades.png) |

| Stats | Settings |
|---|---|
| ![Stats](docs/screenshots/stats.png) | ![Settings](docs/screenshots/settings.png) |

## Controls

- **Move**: on-screen virtual joystick. The joystick type (floating or dynamic) is chosen in Settings.
- **Shoot**: the crosshair button (bottom right).
- With a keyboard (for example in the Unity editor), you can also move with the arrow keys / WASD and shoot with Space.

## 2024 → 2026: what I improved with AI-assisted development

I built this game on my own in 2024. In 2026 I came back to it with Claude Code
connected to the Unity Editor through Unity's `com.unity.pipeline` package, so the
AI could compile, run the game, take screenshots and make builds inside the engine.
I chose each change, reviewed every diff and tested the result. The original 2024
code is kept under the tag [`v1.0-2024`](https://github.com/Yuvallevi60/Space-Shooters/tree/v1.0-2024).

**Engine and builds**
- Upgraded from Unity 2022.3 to Unity 6.3 LTS.
- Fixed player builds that Editor-only code had broken, and added a WebGL build you can play in the browser.
- Fixed saves not being kept in the Web build, with a custom WebGL template.
- Removed unused packages and engine modules, and lowered the import size of oversized sprites.

**Bugs fixed**
- Picking up a second magnet didn't restart it: `StopCoroutine` was called with a new
  enumerator, so it stopped nothing. The `Coroutine` handle is now kept and stopped.
- The Heal Rate upgrade had no effect on auto-heal.
- Game Over could be counted twice, and the player could still act after it.
- A shot or an enemy could be hit more than once in the same physics step.
- An enemy that killed the player by colliding wasn't counted in the score.
- UIManager leaked its subscription to the money-changed event.
- Pressing Play with the game scene open failed, because the managers existed only in the main menu scene.

**Performance**
- Object pooling with `UnityEngine.Pool` for shots, hit effects and damage popups, through a PoolManager.
- Coins register themselves for the magnet, instead of a tag search every frame.
  Name and tag lookups were replaced with static instances.
- No per-frame allocations in the enemy visibility check or in shot lifetimes.

**Architecture**
- A `GameState` state machine (Menu, Playing, Paused, GameOver) replaces scattered boolean flags.
- The managers are created from a prefab before the first scene loads (`RuntimeInitializeOnLoadMethod`).
- Save files are written safely (temp file, then replace). A corrupt file falls back to defaults instead of breaking the game.
- The camera follows from `LateUpdate`, and the HUD counters animate by time instead of frame rate.

## Project structure

```
Assets/
  Scripts/
    Managers/        GameManager, EventManager, DamageManager, SpawnManager, UIManager, SaveManager, PoolManager
    Enemy Related/   Enemy behaviors and enemy shooting
    Drops/           Coin, Heart, Magnet and Shield drops
    Stats/           Player stats, game stats, settings and upgradable stats
  Scenes/            MainMenu, PlayScene
  Prefabs/           Enemies, shots, drops and effects
  Resources/         Managers prefab, created before the first scene loads
  Scriptable Objects/ Drops loot table
```

## Getting started

1. Install **Unity 6.3 LTS (6000.3.29f1)** through Unity Hub, with Android Build Support if you want to build for mobile.
2. Clone the repository and open the folder in Unity Hub (**Add project from disk**).
3. Open `Assets/Scenes/MainMenu.unity` and press **Play**.
4. To build: **File > Build Profiles**, choose Android and press **Build**.

## Credits

I wrote all the code in `Assets/Scripts` in 2024. The 2026 changes were made with AI assistance (see above). Sprites and sound effects were collected from free online sources for learning purposes only. I don't own them, and this project is not commercial. If you own any of these assets and want them removed, please open an issue.

Third-party Unity packages:

- [Joystick Pack](https://assetstore.unity.com/packages/tools/input-management/joystick-pack-107631) by Fenerax Studios: the on-screen joystick.
- Clean Vector Icons (Unity Asset Store): UI icons.
- TextMesh Pro by Unity: UI text.
