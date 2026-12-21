# QA v1 · issue #46 · head ac66893

## Commands
- `super-board-red-evidence.py check --issue 46` · exit 0 · 12 tests red on `bbdf790`, green now
- `super-board-test-areas.py check` · exit 0 · every test has a known area
- `super-board-unity-verify.py --filter SaveRepairTests --filter SettingsMenuTests --category saves --category settings` · exit 0 · EditMode 47/47 · PlayMode 29/29 · 98 s
- `super-board-unity-verify.py` (full suite) · exit 0 · EditMode 60/60 · PlayMode 72/72

## AC ledger (EditMode · PlayMode · screenshot)
| AC | EditMode | PlayMode | Screenshot |
|---|---|---|---|
| 1 clamp + Settings shows it | `SaveRepairTests.cs:227` · `SettingsMenuTests.cs:207` | n/a: no frame logic | n/a: logic only |
| 2 round 0.1 · +Inf · NaN · not above 0 | `SaveRepairTests.cs:246` · `:261` · `:276` · `:72` | n/a | n/a |
| 3 one warning per field, one write, next load silent | `SaveRepairTests.cs:289` | n/a | n/a |
| 4 valid file at bounds + opening Settings write 0 times | `SaveRepairTests.cs:315` · `SettingsMenuTests.cs:126` · `:207` | n/a | n/a |
| 5 SettingsMenu ranges from GameSettings | `SettingsMenuTests.cs:228` · no range literals left in `SettingsMenu.cs` | n/a | n/a |
| 6 tags · red first · areas check | red-evidence exit 0 · test-areas check exit 0 | n/a | n/a |

No screenshots: logic only (`GameSettings.cs`, `SaveManager.cs`, `SettingsMenu.cs` range constants); the bug needs a hand-edited save file, and the Settings controls are asserted in `SettingsMenuTests.cs:207`.

## Security
pr-security-review (wave step, head ac66893): 0 kept, 0 filtered.
