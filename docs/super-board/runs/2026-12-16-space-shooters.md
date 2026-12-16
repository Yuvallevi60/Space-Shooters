## Run 17:12

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #70 | build:advanced → qa:advanced → review:advanced | advanced | Done | PR #73 merged to staging as 02ab2ef; EditMode 38/38, PlayMode 14/14; Back on a real phone left to the owner |

### Events

- 17:12 · remote-control: connecting
- 17:47 · push: ✅ Board run ended: 1 merged, 0 blocked. Records PR, the run merges it: https://github.com/Yuvallevi60/Space-Shooters/pull/74 → Mobile push requested.

### Stops

- none

### Factory problems

- super-qa cannot file off-ticket findings: there is no "Super Ultimate QA" project. Evidence: QA comment on PR #73. game-studio-system#121
- The build lane cannot run the two code-review sub-agents; the builder reviewed the diff alone. Evidence: builder comment on PR #73. game-studio-system#117

### Not checked

- Back on a real Android phone (#70): the owner checks it after the merge
- The key press that calls HandleEscape and the real quit call (#70): the old Input Manager cannot simulate a key
- At 20:9 the Default button in Settings covers the World Scale row: seen by QA, has no ticket

### Owner

- Manual fixes: none recorded. The run merged these records itself: tell the session that judges the run of anything you fixed by hand, for the next run's records; each one counts as an intervention.

## Run 19:34

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #71 | build → qa → review | advanced | Done | PR #77 squash-merged to staging as 5e95ce3 · truth 93/100 · 2 nits open (R1 no mid-game resize test, R2 red file lists 16 of 19 cases) · not checked on a device |

### Events

- 19:34 · remote-control: connecting
- 20:25 · push: ✅ Board run ended: 1 merged, 0 blocked. Records PR, the run merges it: https://github.com/Yuvallevi60/Space-Shooters/pull/78 → Mobile push requested

### Stops

- none

### Factory problems

- The capture script can play old code after a branch switch: QA of #71 measured the old edges until it recompiled (game-studio-system#123)
- The Reviewer guessed the branch name and checkout start created an empty branch, exit 0; it noticed and deleted it (game-studio-system#124)
- The Build lane cannot run code-review's two sub-agents; the Builder reviewed its diff by hand, PR #77 (game-studio-system#117)

### Not checked

- #71 on a real device (Android) and in a WebGL build
- #71: no test that resizing the window during a game leaves the edges alone (R1)

### Owner

- Manual fixes: none recorded. The run merged these records itself: tell the session that judges the run of anything you fixed by hand, for the next run's records; each one counts as an intervention.

## Run 20:52

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #72 | build:advanced → qa:advanced → review:advanced | advanced | Done | PR #79 merged as b1a1651; truth 95/100; one open nit (R1) |

### Events

- 20:52 · remote-control: off: the app could not ask the owner (Claude not in front on this computer)
- 21:09 · remote-control: on: connected after the wave was launched
- 21:10 · push: ✅ Board run ended: 1 merged, 0 blocked. Records PR, the run merges it: https://github.com/Yuvallevi60/Space-Shooters/pull/80 → Mobile push requested.

### Stops

- none

### Factory problems

- super-board-pr-body.sh --time prints GMT although the config timezone is Asia/Jerusalem (printed 19:09 GMT at 21:09 local): game-studio-system#47, evidence added

### Not checked

- #72: the coins label after a purchase is not asserted by a test (Low, QA report)
- #72: the test slider does not set whole numbers like the scene slider (R1, nit, PR #79)

### Owner

- Manual fixes: none recorded. The run merged these records itself: tell the session that judges the run of anything you fixed by hand, for the next run's records; each one counts as an intervention.
