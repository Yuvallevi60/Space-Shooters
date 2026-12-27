# QA v1 · issue 145

- Head tested: bd574baabb1ff16af0fe5421fe3767f7cab99480
- `super-board-unity-verify.py`: ok, EditMode 91/91, PlayMode 105/105, 82 s. All tests, because no area lists `Managers.prefab`
- `super-board-red-evidence.py check`: ok, the old-file test was red on 7c49364 (expected 3, was 2.5)
- AC1: a search of `Assets`, `ProjectSettings` and `Packages` for the old names, in any letter case, finds nothing
- AC2: `SettingsSliderSaveTests` and `SpawnIntervalSettingTests` pass. With the names replaced, every changed file in `Assets` on `staging` equals the branch, except for the new old-file test
- AC2 on screen: the slider moved to 0.6 shows `0.6 s`, and the saved file has `SpawnInterval` (`saved-file.txt`). No Console errors
- AC3: `SaveRepairTests.GameSettings_FileWithTheOldIntervalName_GetsTheDefaultAndKeepsTheOthers`
- The player's real save files have the same hashes before and after the capture
- Security pass: 0 findings (wave result, head bd574ba)
- Test gaps (not written): Low, no test checks the literal key `SpawnInterval` in a file that the game wrote; the capture shows it
