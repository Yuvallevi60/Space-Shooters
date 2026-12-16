# QA v1 · issue 72

- Head tested: a38ecd1c6221ed88e8ae61b408fd3fa04d3d1175
- super-board-unity-verify.py: ok, EditMode 42/42, PlayMode 45/45 (verify.txt)
- super-board-red-evidence.py check: ok, Buy_ShowsTheStatsRealValueInTheLabelAndTheSlider was red (expected 3, was 2)
- AC1: UpgradesMenuTests.cs Buy_ShowsTheStatsRealValueInTheLabelAndTheSlider
- AC2: UpgradesMenuTests.cs Buy_PastTheMaximum_ShowsTheMaximumInTheLabelAndTheSlider
- AC3: UpgradesMenuTests.cs Press_WithoutEnoughCoins_... and Press_OnAStatAtItsMaximum_...
- AC4: red evidence + verify exit 0
- No screenshots: logic only (UpgradesMenu.cs, one line; the upgrade value stays 1 so nothing changes on screen)
- Security pass: 0 findings (wave result, head a38ecd1)
- Test gaps (not written): Low, the coins label after a successful purchase is not asserted.
