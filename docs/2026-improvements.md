# 2026 improvements

The full list of changes made since the tag [`v1.0-2024`](https://github.com/Yuvallevi60/Space-Shooters/tree/v1.0-2024), with AI-assisted development. See the [README](../README.md) for the background.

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
