# QA v1 · issue #138 · tested head 7ac51fa

No screenshots: logic only (`SettingsMenu.cs`, `SettingsSlider.cs`).

## Commands

```
super-board-red-evidence.py check --issue 138   (on 3d73a8e)
red-evidence: ok 7 test(s) failed before the fix and pass now

super-board-test-areas.py check
test-areas: every test has a known area

super-board-unity-verify.py --filter SettingsPressFocusLossTests --category settings   (on 7ac51fa)
unity-verify: compile=ok
unity-verify: tests=ok (24/24 passed)
unity-verify: playmode=ok (42/42 passed)
exit 0

super-board-unity-verify.py --filter SettingsSliderSaveTests   (on 7ac51fa)
unity-verify: playmode=ok (21/21 passed)
exit 0
```

## AC ledger

All in PlayMode. EditMode: none, the behavior needs the scene and Unity's input module. Screenshot: n/a, logic only.

| AC | Test in `Assets/Tests/PlayMode/` |
|---|---|
| 1 proof test | `SettingsPressFocusLossTests.LeavingTheAppDuringAPress_KeepsTheValueTheLabelShows` |
| 2 each slider | the same test, `_KeepsTheSpawnRate`, `_KeepsTheWorldScale` |
| 3 key step after the return | `KeyStepAfterTheReturn_WithNoRelease_WritesOnce`, 3 sliders |
| 4 press on the handle | `LeavingTheAppDuringAPressOnTheHandle_WritesNothing`, 3 sliders |
| 5 drag in focus | `SettingsSliderSaveTests`, 21 cases |

## Gaps QA closed

Two save paths had no test. Both new tests were seen to fail with an uncommitted break, then pass on the restored code.

| Test | Break | Failure |
|---|---|---|
| `LeavingTheAppDuringADrag_KeepsTheValue_AndWritesOnce` | unchanged check off in `SettingsMenu.SaveIfChanged` | Expected 1, was 2 |
| `ReleaseAfterTheReturn_WritesNothingMore` | the same | Expected 1, was 2 |

With `EndHold` not called, 8 of the 13 cases fail. The drag test still passes then: Unity's input module releases a drag itself on focus loss.

## Test gaps (not written)

- Medium: the pause with no focus loss before it is tested on the joystick speed slider only. The three sliders share one loop.

## Not checked

- A real phone. The tests send the focus and pause messages in the Editor, with a simulated touch.
