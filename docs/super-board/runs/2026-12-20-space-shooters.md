## Run 14:56

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #75 | build:advanced → qa:advanced → review:advanced | advanced | Done | PR #84 merged through the gate as d4093f0; no findings, 42/42 EditMode, 51/51 PlayMode, truth 94/100; not checked on a device |
| #43 | build:advanced → qa:advanced → review:halted | halted | Review | PR #85 built and QA v1 passed (42/42 EditMode, 72/72 PlayMode); the Reviewer never ran: a truth-check step read `gh pr checks`, which fails on a branch with no checks, and the helper halted the run |

### Events

- 14:56 · remote-control: connecting

### Stops

- #43 · counted · factory fault: the historian truth check ran `gh pr checks 85`; the branch has no checks, gh exits 1, and the read helper halted the run (exit 79)
- Total #43: 1 counted, 0 not counted, over all runs

### Factory problems

- A truth-check step halted the run on an optional read. truth:historian:#43 ran `pr checks 85 --json name,state` through super-board-github-read.py. The branch has no checks, so gh exits 1 ("no checks reported"); the helper counted 3 failures and wrote github-halt.json (exit 79). The Reviewer never ran, although both truth checks had finished with no defects (wave wf_2087fae1-cd2)
- The wave summary of a halted card is stale: it returned column Ready and prUrl null for #43, while the card is in Review with PR #85 (super-board-wave.js line 386 reports the status the card had at launch)
- lanes.csv seconds are too high for #75 (wave wf_11b6ebb8-325): the transcripts of all 8 agents begin with entries stamped 12:55:48Z, before the wave started, and span() counts from there. Review shows 2294 s, its own work took 293 s (13:29:09 to 13:34:02). Not seen in wave wf_2087fae1-cd2

### Not checked

- The review and merge of #43: PR #85 is a draft and was not reviewed by the Reviewer
- QA filing a bug outside its ticket (#121): no such bug was found, so super-qa-file-bug.sh never ran
- The refusal of checkout start when a card has another branch (#124): no lane used a wrong name
- Both cards on a real phone

### Owner

- Manual fixes: none recorded. Before you merge, add a line here for anything you fixed by hand during the run; each one counts as an intervention.

### Events

- 16:06 · #43 · push: 🛑 Board run stopped: GitHub read halt (factory fault) on #43 before review. #75 merged. → Mobile push requested.

## Run 18:06

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #43 | review:advanced | advanced | Done | PR #85 merged through the gate as dea6a7b; 42/42 EditMode, 72/72 PlayMode, truth 92/100, one open nit (R1: two sliders held at once cause one extra write); not checked on a device |

### Events

- 18:06 · remote-control: on
- 18:06 · resume: the owner approved the resume in the session; github-halt cleared with the corrected read `pr view 85 --json statusCheckRollup`
- 18:19 · push: ✅ Board run ended: 2 merged, 0 blocked. Records PR to merge: https://github.com/Yuvallevi60/Space-Shooters/pull/86 → Mobile push requested.

### Stops

- none

### Factory problems

- lanes.csv seconds are too high again (wave wf_6c4fd7ed-c29, smaller): the transcripts of all 3 agents begin with entries stamped 16:06:24Z, about a minute before the agents did any work, and span() counts from there. Review shows 699 s, its own work took 580 s (16:08:23 to 16:18:03). Same fault as in the 14:56 run
- super-board-usage.sh set needs a reset time for each window, but right after a reset get_usage returns the 5-hour window at 0% with no resetsAt. The run passed now + 5 hours as a stand-in

### Not checked

- QA filing a bug outside its ticket (#121): no such bug was found in either run today
- The refusal of checkout start when a card has another branch (#124): no lane used a wrong name
- Builder self-review (#117): the Builders looked at their diffs, but neither reported a full self-review pass
- Both cards on a real phone

### Owner

- Manual fixes: none recorded. Before you merge, add a line here for anything you fixed by hand during the run; each one counts as an intervention.


### Added after the run


- **Worked in 0.13.4:** every capture printed the commit it played, with no uncommitted changes, and it was the right one (Yuvallevi60/game-studio-system#123). Every lane worked on the card's real branch (Yuvallevi60/game-studio-system#124). The tokens in lanes.csv add up to costs.csv exactly for both cards.
- **Filed factory problems:** the read that halted the run is Yuvallevi60/game-studio-system#139, the stale wave summary is Yuvallevi60/game-studio-system#140, the lanes.csv seconds are Yuvallevi60/game-studio-system#141, the usage reading without a reset time is Yuvallevi60/game-studio-system#142.
- **The cost of #43 is not typical:** its 5% of the weekly plan includes both truth checks twice, because of the halt, and checks the run session made on #75 while #43 was running (lane orchestrator).
- **Share of the 5-hour window (Pro plan):** #75 28% (45 to 73), #43 until the halt 18% (73 to 91), #43 review and merge 16% (0 to 16). Account-wide readings before and after each wave, so they include the run session. A medium card took about a third of the window.
