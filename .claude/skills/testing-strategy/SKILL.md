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

- Unity Test Framework (`com.unity.test-framework`) is installed. The project has **no tests and no assembly definitions** yet.
- Test assemblies use `.asmdef` files and cannot reference the default `Assembly-CSharp`. Testing game code therefore needs a game `.asmdef` first.
- **Adding the first game `.asmdef` restructures the whole project.** Do not do it inside a feature or bug card: stop and raise it as a decision for the owner.
- Once allowed: `Assets/Tests/EditMode/` and `Assets/Tests/PlayMode/`, one `.asmdef` each, referencing the game assembly.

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
