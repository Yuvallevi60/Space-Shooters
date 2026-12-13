# QA v1 - issue #26 (PR #28)

Tested head `399e45a` in the main checkout, through the open Editor (pid 12068, not restarted). Unity 6000.3.29f1, EditMode.

| Check | Command | Result |
|---|---|---|
| Red evidence | `super-board-red-evidence.py check --issue 26 --config .claude/super-board/configs/space-shooters.json` | exit 0, 6 tests red on `944af57` (UnauthorizedAccessException from the temp write), green now |
| Independent red | pre-fix `SaveManager.cs` from `944af57` in the working tree only, `super-board-unity-verify.py --filter SaveFailureTests` | exit 1, 6/6 failed (`red-prefix-944af57.txt`); file restored, never committed |
| Compile + EditMode | `super-board-unity-verify.py` | exit 0, 19/19 passed, 29 s (`green-399e45a.txt`) |
| Security | `pr-security-review` on `origin/staging...399e45a` | 0 findings |

## AC ledger (EditMode is the only rung; no UI change)

| AC | Test |
|---|---|
| 1 GameOver ends from Playing and Paused, counted once | `GameOver_WhenStatsSaveFails_EndsTheGameAndCountsItOnce(Playing/Paused)` `SaveFailureTests.cs:67-83` |
| 2 SaveFile no throw, one error with file + reason, old save unchanged | `SaveFile_WhenTempFileCannotBeWritten_LogsOneErrorAndKeepsTheOldSave` `SaveFailureTests.cs:85-97` |
| 3 next successful save includes the failed game | `FailedStatsSave_IsWrittenByTheNextSuccessfulSave` `SaveFailureTests.cs:99-114` |
| 4 LoadFile usable for missing and repaired file | `LoadFile_MissingFileAndWriteFails_ReturnsDefaults`, `LoadFile_RepairedFileAndWriteFails_ReturnsRepairedData` `SaveFailureTests.cs:116-145` |
| 5 tests red before, verify exits 0 | red evidence + this report |

## Test the tests

- "Exactly one error": `LogAssert.Expect` once plus `NoUnexpectedReceived`; a second `LogError` fails the test.
- Narrowing the catch back to `IOException` is the pre-fix state: all 6 fail (independent red above).

## Test gaps (not written)

- Medium: a failure in the final step (temp write works, then `File.Replace` and the fallback `File.WriteAllText(path)` both fail, e.g. a read-only `gameStats.json`) is caught by the new outer `catch` but has no test. It also leaves `<file>.tmp` behind. Not in the ACs.
- Low: the LoadFile tests do not call `LogAssert.NoUnexpectedReceived()`; Unity still fails a test on an unexpected error log.
- Not verified in Play Mode or on device: the issue's manual repro (blocked temp file in `persistentDataPath`, die in `PlayScene`) was not run.
