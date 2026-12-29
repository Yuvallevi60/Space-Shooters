---
name: testing-strategy
description: Testing strategy for this Unity project. Use when deciding what to test, where tests go, EditMode vs PlayMode, how to run tests or the compile check, and what counts as evidence for a Unity change.
---

# Testing strategy (Unity)

Written for this project (Unity 6.3, 2D mobile). It replaces web-oriented testing guides: no Vitest, Jest, Playwright or browser routes here.

## The checks, cheapest first

| Check | Command | Proves |
| --- | --- | --- |
| Compile | `super-board-unity-verify.py --tests none` | C# scripts compile. Nothing about behavior. |
| Compile + EditMode tests | `super-board-unity-verify.py --tests editor` | Pure logic, without entering Play Mode. |
| Compile + EditMode + PlayMode tests | `super-board-unity-verify.py` | Also behavior over frames: scenes, physics, coroutines. PlayMode runs async in the open Editor. `playmode=none` means it found no PlayMode tests, which is wrong here. |

- The checks run in the main checkout, through the Unity Editor that is open on it. There are no card worktrees.
- Allow at least 10 minutes for any Unity command: if no Editor is open, the script starts one first.
- Read results from the command's exit code and the printed error lines, never from the full Unity log.
- Unity locks a project folder per process. Never run batchmode beside an open Editor.

## Where tests go

- Unity Test Framework (`com.unity.test-framework`) is installed.
- Game code compiles into the `SpaceShooters` assembly (`Assets/Scripts/SpaceShooters.asmdef`). Test assemblies reference it by name; they cannot reference the default `Assembly-CSharp`.
- EditMode tests: `Assets/Tests/EditMode/`, assembly `SpaceShooters.Tests.EditMode`. Add new EditMode test files there.
- PlayMode tests: `Assets/Tests/PlayMode/`, assembly `SpaceShooters.Tests.PlayMode`. A test that plays a game in `PlayScene` derives from `PlaySceneTest`: write the saves with `WriteSave`, then call `CreateManagers`, then `yield return StartGame()`.
- New game code that uses another package or assembly must add that reference to `SpaceShooters.asmdef`.

### Running tests from the CLI

```bash
super-board-unity-verify.py                       # compile, then all EditMode and PlayMode tests
super-board-unity-verify.py --tests editor        # compile, then the EditMode tests only
super-board-unity-verify.py --filter MyTestName   # compile, then the matching tests in either mode
```

- Run it from the project root. Exit 0 = compiled and all passed, 1 = compiler errors or failed tests; other codes = the run itself failed (see `--help`).

## What to test

- **EditMode first:** pure logic with clear inputs and outputs (stat math, upgrade costs, save validation, state transitions). Fast and deterministic.
- **PlayMode only when frames matter:** scene loading, collisions, timing, a state change across a scene load.
- **A bug whose symptom shows in a scene** (an exception in `Awake`/`Start`, a scene that does not load, a run that does not start) needs a PlayMode test of the issue's repro steps, besides the EditMode tests of the logic.
- **A PlayMode test never changes the player's real save files.** `PlaySceneTest` points `SaveManager.SaveFolder` at a temporary folder. Its teardown unloads `PlayScene` and `MainMenu` and asserts that both are gone before it sets `SaveFolder` back to `null`.
- **Entering Play Mode itself can write the real saves**, with or without tests: `ManagersBootstrap` loads them before any test code. A missing save, or one with damaged content (a copy of it is kept as `.corrupt`), is recovered from a complete `<file>.tmp` next to it; the load writes defaults only when there is no usable `.tmp`. It also rewrites a save it had to repair. A file that could not be read is left as it is, and is not saved to until a later load succeeds or the player resets it. Valid saves are only read, so their hashes stay the same over a PlayMode run.
- Test behavior through public methods. Do not test private methods or Unity's own behavior.
- Prefer extracting logic out of `MonoBehaviour` into plain C# classes over complex PlayMode setups.

## What a test cannot prove here

- Game feel, balance and visuals are the owner's call. Provide evidence (Play Mode screenshots at 16:9 and 20:9, logs, numbers), not a verdict.
- On-device behavior (Android FPS, the Back button) needs a device. Say "not verified on device" when that applies.

## Evidence

Every claim cites a fresh command result (see `verification-before-completion`): the command, its exit code, and the pass/fail counts or error lines.
