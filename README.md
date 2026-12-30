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
- **Settings**: joystick type and speed, enemy spawn interval and world scale.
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

## 2024 → 2026: AI-assisted improvements

I built this game on my own in 2024. In 2026 I came back to it with Claude Code
connected to the Unity Editor through Unity's `com.unity.pipeline` package, so the
AI could compile, run the game, take screenshots and make builds inside the engine.
With it, I upgraded the project to Unity 6.3 LTS, fixed bugs such as a magnet
power-up that `StopCoroutine` never really stopped, added object pooling, and
replaced scattered game flags with a `GameState` state machine. I chose each
change, reviewed every diff and tested the result.

- Full list of changes: [docs/2026-improvements.md](docs/2026-improvements.md)
- The original 2024 code: tag [`v1.0-2024`](https://github.com/Yuvallevi60/Space-Shooters/tree/v1.0-2024)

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
