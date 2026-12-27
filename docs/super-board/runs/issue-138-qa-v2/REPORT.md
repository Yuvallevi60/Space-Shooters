# QA v2 · issue #138 · tested head 8c6dde9

No screenshots: logic only (`SettingsMenu.cs`, `SettingsSlider.cs`).
This round answers the Reviewer's R1: no test covered a focus loss with no pause after it.

## Commands

```
super-board-test-areas.py check
test-areas: every test has a known area

super-board-unity-verify.py --filter SettingsPressFocusLossTests --category settings   (on 8c6dde9)
unity-verify: compile=ok
unity-verify: tests=ok (24/24 passed)
unity-verify: playmode=ok (48/48 passed)
exit 0

super-board-red-evidence.py check --issue 138   (on 8c6dde9)
red-evidence: NOTE changed since it failed on f792f2f50: Assets/Tests/PlayMode/SettingsPressFocusLossTests.cs
red-evidence: ok 7 test(s) failed before the fix and pass now
exit 0

super-board-unity-verify.py --filter SettingsSliderSaveTests   (on 8c6dde9)
unity-verify: playmode=ok (21/21 passed)
exit 0
```

## R1: the new tests, and the proof that they can fail

With `SettingsMenu.OnApplicationFocus` doing nothing (an uncommitted break), the 13 older cases passed and the 6 new ones failed. So the Reviewer was right. With the code restored all 19 pass.

| Test | Slider | Failure with the break |
|---|---|---|
| `LosingOnlyTheFocusDuringAPress_KeepsTheValueTheLabelShows` | joystick speed | expected 20, was 12 |
| the same | spawn rate | expected 5, was 2.5 |
| the same | world scale | expected 3, was 2 |
| `KeyStepAfterOnlyTheFocusWasLost_WithNoRelease_WritesOnce` | each of the three | expected 1 save, was 0 |

## AC ledger

All in PlayMode, in `Assets/Tests/PlayMode/`. EditMode: none, the behavior needs the scene and Unity's input module. Screenshot: n/a, logic only.

| AC | Test |
|---|---|
| 1 proof test | `SettingsPressFocusLossTests.cs:25` |
| 2 each slider | `SettingsPressFocusLossTests.cs:63`, 3 sliders, focus loss only; with a pause `:25`, `:38`, `:50` |
| 3 key step after the return | `SettingsPressFocusLossTests.cs:89`, 3 sliders, focus loss only; with a pause `:116` |
| 4 press on the handle | `SettingsPressFocusLossTests.cs:129`, 3 sliders |
| 5 drag in focus | `SettingsSliderSaveTests`, 21 cases |

## Test gaps (not written)

- Medium: the pause with no focus loss before it is tested on the joystick speed slider only. The three sliders share one loop.

## Not checked

- A real phone. The tests send the focus and pause messages in the Editor, with a simulated touch.
