# QA v1 - issue #13 (PR #14)

Tested head `6a7af3c` plus QA tests. Unity 6000.3.29f1, batchmode, EditMode.

| Check | Command | Result |
|---|---|---|
| Compile | `bash .claude/bin/unity-verify.sh` | exit 0, 162 s |
| EditMode tests | Unity `-runTests -testPlatform EditMode` | exit 0, 13/13 passed (`editmode-results.xml`) |
| Mutation | `PlayerStats.Repair`: missing-stat add removed, `<= MaxValue` made `<` | exit 2, 3 failed as expected (`mutant-results.xml`); mutant not committed |

Mutation result: with the add removed, the missing-stat test fails with the issue's error,
`ArgumentException: Stat with name Defense not found.` (AC5 "fails on the current code").

## AC ledger (EditMode is the only rung; no UI)

| AC | Test |
|---|---|
| 1 missing stat | `PlayerStats_MissingStat_IsAddedWithDefaultAndOthersKeepSavedValues` |
| 2 value out of range | `PlayerStats_ValueOutsideRange_IsResetToDefault`; QA boundary `PlayerStats_ValueAtMinOrMax_IsKeptAndNotRewritten` |
| 3 settings at 0 or below | `GameSettings_ZeroOrNegativeField_IsResetToDefault` x3 |
| 4 warn + save back, valid untouched | `Repair_IsSavedBack_SoTheNextLoadHasNoWarning`; QA `GameSettings_Repair_IsSavedBack_SoTheNextLoadHasNoWarning`; `ValidSaves_LogNothingAndAreNotRewritten` |
| 5 tests + compile | this report |

## Test gaps (not written)

- Medium: a stat entry with missing `MinValue`/`MaxValue` (`{"Name":"Defense"}` loads as 0/0/0) passes repair and keeps Defense at 0. Not in the ACs.
- Low: NaN values (`!(x > 0)` form) have no test; JsonUtility round-trip of NaN not checked.
- Not verified on device; no Play Mode run of the issue's manual repro.
