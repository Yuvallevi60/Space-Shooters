# QA v1 - issue #18 (PR #35)

Tested head `7e9552c` in the main checkout, through the open Editor (pid 12068, not restarted). Unity 6000.3.29f1, EditMode.

| Check | Command | Result |
|---|---|---|
| Red evidence | `super-board-red-evidence.py check --issue 18 --config .claude/super-board/configs/space-shooters.json` | exit 0, 3 tests red on `eb06047` and on `e285f35`, green now |
| Compile + EditMode | `super-board-unity-verify.py` | exit 0, 23/23 passed, 26 s |
| Security | `pr-security-review` on `staging...7e9552c` | 0 findings (local save-file load, no network, auth, secrets or code execution) |

## AC ledger (EditMode is the only rung; no UI change)

| AC | Test |
|---|---|
| 1 default Min/Max, in-range Value kept, else default, one warning, saved back | `PlayerStats_StatWithNoMinOrMax_GetsDefaultRangeAndDefaultValue` (Defense 1, range 1-5), `..._KeepsValueInsideDefaultRange` (3 kept), `PlayerStats_RangeFromSave_IsReplacedByDefaultRange_AndSavedBack` (second load logs nothing) |
| 2 NaN Value reset to default | `PlayerStats_NaNValue_IsResetToDefault` |
| 3 valid save logs nothing, not rewritten | `ValidSaves_LogNothingAndAreNotRewritten`, `PlayerStats_ValueAtMinOrMax_IsKeptAndNotRewritten` (timestamp unchanged) |
| 4 verify exits 0 | this report |

## Test the tests

- Red evidence: the 3 new tests that exercise the bug failed on the pre-fix code (50.0 vs 1.0, 0.0 vs 1.0, expected warning missing) and pass now.
- `PlayerStats_NaNValue_IsResetToDefault` is not red before the fix: the issue says the old code already handled NaN.

## Test gaps (not written)

- Low: a NaN `MinValue` or `MaxValue` in the save is covered by the same `!=` check but has no test of its own.
- Low: the NaN test calls `Repair` directly, not `LoadFile`, so it does not check the warning or the save-back for NaN.
- Not verified in Play Mode: the game start with a damaged save moved to #34.
