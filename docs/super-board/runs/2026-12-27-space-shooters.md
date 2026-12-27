## Run 17:18

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #137 | proof:fails → build:advanced → qa:advanced → review:advanced | advanced | Done | PR #147 merged to staging as b8f2d91 (verify green, truth 93/100). One non-blocking nit open: SpawnRow_LabelValueAndSliderDoNotTouch lacks the settings category |

- 🔎 #137 proof · fails at a5de4bd9c: SpawnRateSettingTests.HigherValue_ChangesTheEnemiesAsTheLabelSays (expected < 0.776s, was 4.78s); no note.

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #138 | proof:fails → build:advanced → qa:advanced → review:bounced | bounced | QA | Round 1, PR #148. R1: no test covers a focus loss without a pause (AC2, AC3), SettingsPressFocusLossTests.cs:197. No bug found in the code; truth-check 92/100 |

- 🔎 #138 proof · fails at b8f2d913c: SettingsPressFocusLossTests.LeavingTheAppDuringAPress_KeepsTheValueTheLabelShows expected 20 but was 12; bug still there, build.

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #138 | qa:advanced → review:advanced | advanced | Done | PR #148 merged to staging as 076a266 (truth-check 93/100). R1 fixed. Non-blocking nit R2 open: the PR body cites a QA v1 failure the report does not record. Not tried on a phone |
| #139 | proof:fails → build:advanced → qa:advanced → review:advanced | advanced | Done | PR #149 merged to staging as ee1de24 (gate verify green, truth 94/100). Copied slider test helpers filed as #150 in Backlog |

- 🔎 #139 proof · fails at 076a26694: SettingsSaveRetryTests.SameValueChosenAgainAfterAFailedSave_ReachesTheDisk, joystick speed expected 20.0 but was 12.0; compile ok, no saves note.

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #145 | build:advanced → qa:advanced → review:advanced | advanced | Done | PR #151 merged to staging as bdb885e (gate verify green, truth 96/100). Non-blocking nit R1 open: no automated test checks the literal save key SpawnInterval |

- ✅ decisions kept on all four cards, compared by the run session with the merged diffs: #137 D1-D3, #138 D1-D2, #139 D1-D3, #145 D1

### Events

- 17:18 · remote-control: connecting (turned on by the run)
- 17:19 · skill-fallback: not installed, fallback used: ponytail:ponytail -> simplest-solution-first, ponytail:ponytail-review -> over-engineering-ladder
- 19:33 · push: ✅ Board run ended: 4 merged, 0 blocked. Records PR, the run merges it: https://github.com/Yuvallevi60/Space-Shooters/pull/152 → Mobile push requested.

### Stops

- none

### Factory problems

- Classify searches the disk for the factory scripts; on cards 138 and 145 it ran them from factory 0.11.1, on 137 and 139 a full-disk search took about 2 minutes (Yuvallevi60/game-studio-system#190)
- github-read refuses a read-only GraphQL query without the word query; hit 3 of 5 Review lanes (Yuvallevi60/game-studio-system#191)
- QA passed card 138 while its tests did not prove focus loss alone; one extra QA and Review round, about 15 minutes (Yuvallevi60/game-studio-system#192)

### Not checked

- An approved card moved from Blocked to Ready goes straight to Review (factory 0.20.2): no card stopped at the merge gate in this run
- The settings fixes on a phone: tested only in the Editor with a simulated touch

### Owner

- Manual fixes: none recorded. The run merged these records itself: tell the session that judges the run of anything you fixed by hand, for the next run's records; each one counts as an intervention.
