## Run 17:47

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #112 | build:advanced → qa:advanced → review:human-gate | human-gate | Blocked | PR #119: 438 changed lines > 400, the owner merges or approves; two nits open |

### Events

- 17:47 · remote-control: connecting at start, then on
- 17:47 · skill-fallback: not installed, fallback used: ponytail:ponytail -> simplest-solution-first, ponytail:ponytail-review -> over-engineering-ladder
- 18:19 · #112 · push: 🙋 #112 needs you: Review and merge PR #119 (438 changed lines), or comment `done` on issue #112 to approve it → Mobile push requested.
- 18:20 · push: ✅ Board run ended: 0 merged, 1 blocked. Records PR to merge: https://github.com/Yuvallevi60/Space-Shooters/pull/120 → Mobile push requested.

### Stops

- #112 · not counted · merge gate: size, 438 changed lines > 400 (361 of them tests); the owner merges or approves PR #119
- Total #112: 0 counted, 1 not counted, over all runs

### Factory problems

- none

### Not checked

- PR #119: no Android or WebGL run
- PR #119: the merge gate stopped at the size rule, before its own full test run on staging merged with the branch
- PR #119: a save folder that is missing for a moment at load is still treated as no save (nit R2, from reading the code)

### Owner

- Manual fixes: none recorded. Before you merge, add a line here for anything you fixed by hand during the run; each one counts as an intervention.

## Run 18:31

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #112 | review:advanced | advanced | Done | PR #119 merged to staging as 0ed13685d after owner approval; three nits open (R1-R3); no Android or WebGL run |

### Events

- 18:31 · remote-control: stayed off: the app could not ask the owner (Claude was not in front)
- 18:31 · skill-fallback: not installed, fallback used: ponytail:ponytail-review -> over-engineering-ladder
- 18:39 · push: Board run ended: 1 merged, 0 blocked. Records PR, the run merges it: https://github.com/Yuvallevi60/Space-Shooters/pull/121 → Mobile push not sent (Remote Control inactive). · not delivered (Remote Control off)

### Stops

- none

### Factory problems

- none

### Not checked

- Card #112: no Android or WebGL run of the save fix
- Card #112: nits R1, R2 and R3 of PR #119 stay open; R2 was read from the code, not run

### Owner

- Manual fixes: none recorded. The run merged these records itself: tell the session that judges the run of anything you fixed by hand, for the next run's records; each one counts as an intervention.

## Run 19:45

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #117 | preflight:blocked | blocked | Blocked | too big: estimate 450-650 changed lines, over the 400 cap; the owner accepts one big PR or splits the card |

### Events

- 19:45 · remote-control: off: the app asks the owner first and could not just now (Claude must be in front on this computer)
- 19:45 · skill-fallback: not installed, fallback used: ponytail:ponytail -> simplest-solution-first, ponytail:ponytail-review -> over-engineering-ladder
- 19:48 · #117 · push: 🙋 #117 needs you: Accept a PR over 400 lines for #117 in a comment and drag it to Ready, or split the card → Mobile push not sent (Remote Control inactive) · not delivered (Remote Control off)
- 19:49 · push: ✅ Board run ended: 0 merged, 1 blocked. Records PR to merge: https://github.com/Yuvallevi60/Space-Shooters/pull/123 → Mobile push not sent (Remote Control inactive) · not delivered (Remote Control off)

### Stops

- #117 · counted · pre-flight held the card as too big (estimate 450-650 lines, cap 400). Doubt: the size cap is a policy, but preparation could have found the size before the owner moved the card to Ready
- Total #117: 1 counted, 0 not counted, over all runs

### Factory problems

- a prepared card (#117) was held as too big only at the Builder pre-flight; lint criterion 15 did not catch it in preparation: https://github.com/Yuvallevi60/game-studio-system/issues/170

### Not checked

- the size of #117 is a pre-flight estimate; nothing was built
- the stored proof of #117 was not run again: pre-flight held the card first

### Owner

- Manual fixes: none recorded. Before you merge, add a line here for anything you fixed by hand during the run; each one counts as an intervention.

## Run 20:17

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #117 | comments:updated | updated | Ready | owner comment worked in: D5 (one PR, also over 400 lines) and Risk extended |
| #117 | proof:fails → build:advanced → qa:advanced → review:human-gate | human-gate | Blocked | PR #124 at e298a8e, no blocking finding; merge gate exit 7 (size: 542 changed lines, cap 400, expected by D5) |

- 🔎 #117 proof · fails at 66a3c732d: PurchaseSaveTests.Buy_WhenTheUpgradeCannotBeWritten_TheCoinsAreNotLostAfterARestart, expected 10 coins, got 0

### Events

- 20:17 · remote-control: off: the app asks the owner first and could not (Claude was not in front)
- 20:18 · skill-fallback: not installed, fallback used: ponytail:ponytail -> simplest-solution-first, ponytail:ponytail-review -> over-engineering-ladder
- 20:41 · remote-control: on: connected during wave 1
- 20:42 · #117 · push: 🙋 #117 needs you: Review and merge PR #124, or comment `done` on issue #117 to approve it → Mobile push requested
- 20:43 · push: ✅ Board run ended: 0 merged, 1 blocked. Records PR to merge: https://github.com/Yuvallevi60/Space-Shooters/pull/125 → Mobile push requested

### Stops

- #117 · not counted · merge gate: PR #124 has 542 changed lines, over the 400 cap; the owner accepted one big PR in D5 and approves the merge
- Total #117: 1 counted, 1 not counted, over all runs

### Factory problems

- guard-forged-approval.py denied a harmless command of the QA lane on #117: it read the closing word of a shell loop as an approval (game-studio-system#172)

### Not checked

- the full test run of the merge gate on PR #124: the gate stopped at the size cap first; the last run is QA on 43b7eb4 (EditMode 90/90, PlayMode 76/76), and the head e298a8e adds only logs
- the new save file on a phone: tested only in the Editor on Windows
- no test that leftover gameStats.json and playerStats.json are ignored (D1), and none for the direct-write fallback in SaveManager.WriteFile

### Owner

- Manual fixes: none recorded. Before you merge, add a line here for anything you fixed by hand during the run; each one counts as an intervention.

## Run 21:01

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #117 | proof:started → build:advanced → qa:advanced → review:advanced | advanced | Done | PR #124 squash-merged to staging as bcc1f1e; the owner approved head e298a8e. R1 (covered by #113) and R2 (no test that the two old save files are ignored, no card) stay open as non-blocking |

- 🔎 #117 proof · started (commit 3b16e506e): the card has a branch, so its proof was looked at before the first build; no note on saves.

### Events

- 21:01 · remote-control: off: the app could not ask the owner (Claude was not in front on the computer)
- 21:01 · skill-fallback: not installed, fallback used: ponytail:ponytail -> simplest-solution-first, ponytail:ponytail-review -> over-engineering-ladder
- 21:19 · push: ✅ Board run ended: 1 merged, 0 blocked. Records PR, the run merges it: https://github.com/Yuvallevi60/Space-Shooters/pull/127 → Mobile push not sent (Remote Control inactive) · not delivered (Remote Control off)

### Stops

- none

### Factory problems

- an approved card (#117) that was moved from Blocked to Ready was built and tested again on an unchanged head; the planner resumes only from Blocked: https://github.com/Yuvallevi60/game-studio-system/issues/174
- the Reviewer rule "any not fixed, bounce" conflicts with an owner approval of the same head; the lane merged by its own exception (#117, R1 and R2): https://github.com/Yuvallevi60/game-studio-system/issues/175

### Not checked

- the new save file on a phone: tested only in the Editor on Windows
- no test that leftover gameStats.json and playerStats.json are ignored (D1); no card covers it
- the direct-write fallback in SaveManager.WriteFile can still damage the save (#113, in Backlog)

### Owner

- Manual fixes: none recorded. The run merged these records itself: tell the session that judges the run of anything you fixed by hand, for the next run's records; each one counts as an intervention.
