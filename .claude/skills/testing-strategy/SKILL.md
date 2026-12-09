---
name: testing-strategy
description: Testing strategy for this Unity project. Use when deciding what to test, where tests go, EditMode vs PlayMode, how to run tests or the compile check, and what counts as evidence for a Unity change.
---

# Testing strategy (Unity)

Written for this project (Unity 6.3, 2D mobile). It replaces web-oriented testing guides: no Vitest, Jest, Playwright or browser routes here.

## The checks, cheapest first

| Check | Command | Proves |
| --- | --- | --- |
| Compile | `bash .claude/bin/unity-verify.sh` | C# scripts compile. Nothing about behavior. |
| EditMode tests | Unity batchmode with `-runTests -testPlatform EditMode -testResults <file.xml>` (no `-quit`) | Pure logic, without entering Play Mode. |
| PlayMode tests | same, with `-testPlatform PlayMode` | Behavior over frames: scenes, physics, coroutines. |

- Allow at least 10 minutes for any Unity command: a worktree without `Library` does a full import first.
- Read results from the command's exit code and the result XML or the printed error lines, never from the full Unity log.
- Unity locks a project folder per process. Run batchmode in the card's worktree, never in the owner's main checkout.

## Where tests go

- Unity Test Framework (`com.unity.test-framework`) is installed.
- Game code compiles into the `SpaceShooters` assembly (`Assets/Scripts/SpaceShooters.asmdef`). Test assemblies reference it by name; they cannot reference the default `Assembly-CSharp`.
- EditMode tests: `Assets/Tests/EditMode/`, assembly `SpaceShooters.Tests.EditMode`. Add new EditMode test files there.
- PlayMode tests: no assembly yet. A card that needs one may add `Assets/Tests/PlayMode/` with its own `.asmdef` referencing `SpaceShooters`, `UnityEngine.TestRunner` and `UnityEditor.TestRunner`, plus `nunit.framework.dll` (copy the EditMode asmdef, without the Editor-only platform).
- New game code that uses another package or assembly must add that reference to `SpaceShooters.asmdef`.

### Running EditMode tests from the CLI

```bash
"D:/Unity/Hub/Editor/6000.3.29f1/Editor/Unity.exe" -batchmode -nographics \
  -projectPath "<project, Windows path>" \
  -runTests -testPlatform EditMode \
  -testResults "<path>/editmode-results.xml" -logFile "<path>/editmode.log"
```

- No `-quit` with `-runTests`. Exit 0 = all passed, 2 = some tests failed; other codes = the run itself failed (read the log's error lines).

## What to test

- **EditMode first:** pure logic with clear inputs and outputs (stat math, upgrade costs, save validation, state transitions). Fast and deterministic.
- **PlayMode only when frames matter:** scene loading, collisions, timing, a state change across a scene load.
- Test behavior through public methods. Do not test private methods or Unity's own behavior.
- Prefer extracting logic out of `MonoBehaviour` into plain C# classes over complex PlayMode setups.

## What a test cannot prove here

- Game feel, balance and visuals are the owner's call. Provide evidence (Play Mode screenshots at 16:9 and 20:9, logs, numbers), not a verdict.
- On-device behavior (Android FPS, the Back button) needs a device. Say "not verified on device" when that applies.

## Evidence

Every claim cites a fresh command result (see `verification-before-completion`): the command, its exit code, and the pass/fail counts or error lines.
