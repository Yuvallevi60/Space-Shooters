# QA v1 · issue #97 · head 1c3c938

No screenshots: logic only (`ScoreKeeper.cs`, `UIManager.cs`, one non-visual object in `PlayScene.unity`).

## Commands

```
super-board-red-evidence.py check --issue 97 --config .claude/super-board/configs/space-shooters.json
red-evidence: was red ScoreKeeperTests.ScoreAndMoney_WithHudDisabled_AreStillCountedOnce: Score Expected: 5 But was: 0
red-evidence: ok 1 test(s) failed before the fix and pass now

super-board-test-areas.py check        -> every test has a known area
super-board-test-areas.py select --stage qa --card 97 --base staging
  -> all tests: code no line lists: Assets/Scenes/PlayScene.unity

super-board-unity-verify.py
unity-verify: compile=ok
unity-verify: tests=ok (60/60 passed)
unity-verify: playmode=ok (75/75 passed)
unity-verify: ok tests=60/60 playmode=75/75 seconds=67 restarted=no
```

## AC ledger

| AC | EditMode | PlayMode | Screenshot |
|---|---|---|---|
| 1 UIManager no longer counts; ScoreKeeper in PlayScene does | n/a: code read, `UIManager.cs` has no `OnScoreChanged`/`OnMoneyChanged`/`Score`/`Coins` write; `PlayScene.unity:6136` `Score Keeper` with `ScoreKeeper` guid `0e027ca7…` | `ScoreKeeperTests.cs:24` (HUD disabled, counts only through ScoreKeeper) | n/a: logic only |
| 2 +5 / +3 once, HUD enabled and disabled | none | `ScoreKeeperTests.cs:14`, `:24`, assert `:68-69` | n/a: logic only |
| 3 HUD texts read 10 and 4 within 2 s | none | `ScoreKeeperTests.cs:34`, deadline `:51-56` | n/a: logic only |
| 4 existing suites pass, RestartTests included | `RestartTests` 60/60 | `RestartInPlaySceneTests.cs:15` 75/75 | n/a |
| 5 [owner] real Android phone | n/a: owner checks it after the merge | | |

## Edge cases

- Double count with the HUD on: pinned, `ScoreKeeperTests.cs:14` (a second subscriber gives +10).
- Score vs coins swapped: pinned, separate asserts `:68` and `:69`.
- Restart reload: score from a real enemy kill counted and reset to 0 after reload, `RestartInPlaySceneTests.cs:24-50`.
- Stale subscription after Restart (old ScoreKeeper still counting in the new game): gap, Medium. Witness: after Restart, `ScoreChanged(5)` should add exactly 5. `OnDisable` unsubscribes, same pattern UIManager used.

## Test gaps (not written)

- Medium: no test raises an event after a Restart reload to pin "counted once" in the second game.
