## Run 11:03

### Events

- 11:03 · remote-control: refused: the owner said no to the app prompt; Remote Control stays off

## Run 11:04

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #48 | build → qa → review | advanced | Done | PR #51 merged as d49c3b7 through the gate; verify 35/35; waiver accepted; security 0 findings; truth-check 92 |

### Events

- 11:05 · remote-control: refused: the app could not ask the owner (Claude not in front on this computer); stays off
- 11:07 · workaround: planner flagged #48: CRLF body hid ## Blocked by (game-studio-system#42); body rewritten LF-only, text unchanged
- 11:20 · push: ✅ Board run ended: 1 merged, 0 blocked. Records PR, the run merges it: https://github.com/Yuvallevi60/Space-Shooters/pull/52 → Mobile push requested. (Remote Control off)

### Stops

- none

### Factory problems

- deps parser still misses `## Blocked by` in CRLF issue bodies on 0.10.2: planner flagged #48 (body written by lint on Windows, 37 CR chars); orchestrator rewrote the body LF-only; evidence added to game-studio-system#42
- stale workflow-wave.lock (STARTED 2026-12-14T09:02:54Z, no wave or session running) found at run start and replaced; its source is unknown
- Remote Control could not be turned on from the config: set_remote_control refused because the app could not ask the owner (Claude not in front); no fallback path

### Not checked

- security filter stage: the finder returned 0 findings on PR #51, so no security:filter step ran
- criteria 2 and 3 of #48 in a running game: checked in the diff only; PlayMode tests are #50

### Owner

- Manual fixes: none recorded. The run merged these records itself: tell the session that judges the run of anything you fixed by hand, for the next run's records; each one counts as an intervention.

## Run 12:22

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #54 | build:advanced → qa:advanced → review:advanced | advanced | Done | PR #55 merged by the gate as 63584b9 on staging; verify 35/35; red-evidence waiver accepted; truth 92/100 |

### Events

- 12:22 · remote-control: set_remote_control(self, enabled=true) → connecting (first call: auto mode gave no verdict, input rewritten by a hook adding "session"; second call with that input → {"remoteControlState":"connecting"})
- 12:35 · push: ✅ Board run ended: 1 merged, 0 blocked. Records PR, the run merges it: https://github.com/Yuvallevi60/Space-Shooters/pull/56 → Mobile push requested.

### Stops

- none

### Factory problems

- none

### Not checked

- Remote Control reached only "connecting" at set time; "on" was not re-checked
- Android frame rate and PlayMode coverage were out of scope; #54 changes no behavior

### Owner

- Manual fixes: none recorded. The run merged these records itself: tell the session that judges the run of anything you fixed by hand, for the next run's records; each one counts as an intervention.
