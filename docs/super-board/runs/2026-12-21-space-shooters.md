## Run 14:29

| Card | Lanes | Final | Column | Detail |
|---|---|---|---|---|
| #46 | build:advanced → qa:advanced → review:advanced | advanced | Done | merged fc95feb via PR #91; 6/6 ACs; R1 whole-number slider gap outside ACs left for owner |
| #69 | qa:advanced → review:advanced | advanced | Done | merged a8b7e81 via PR #92; 3 non-blocking nits R1-R3 |

### Events

- 14:29 · remote-control: refused: the app could not ask the owner (Claude not in front); state off
- 15:04 · push: ✅ Board run ended: 2 merged, 0 blocked. Records PR, the run merges it: https://github.com/Yuvallevi60/Space-Shooters/pull/93 → Mobile push requested.

### Stops

- none

### Factory problems

- #69: the security pass never saw the Tester's diff. On a `qa` card there is no Builder, so `security:find:#69` ran before the Tester opened PR #92 and returned "no diff: no open PR" (wave `wf_c6b805ff-b06` journal; QA comment on #69: "0 findings (no diff at the time of the pass)"). The merged test and docs change had no security pass. Issue: Yuvallevi60/game-studio-system#148.
- #69: the Tester committed the red-evidence break and reverted it on the branch (`e37d63d`, `2408c4f`). The card and `super-qa` SKILL.md:81 say the mutation never reaches a commit. The squash merge kept it off `staging`. Reviewer finding R2 on PR #92. Issue: Yuvallevi60/game-studio-system#149.
- #69: the QA pass comment on PR #92 has no `Local tests:` line, which `super-qa` SKILL.md:153 requires. Reviewer finding R3 on PR #92. Issue: Yuvallevi60/game-studio-system#150.

### Not checked

- #69: no device build of the PlayMode test assembly. The `#if UNITY_EDITOR` guard was checked by reading and in the Editor only.
- #69: the reused-shot hit was not proven red on its own; the break fails the first life first (QA comment on #69, reviewer R1 on PR #92).
- #46: no Play Mode screenshots, logic only; the bug needs a hand-edited save file (QA comment on PR #91).
- #46: -Infinity and a spawn rate of 4.96 rounding up to 5 have no tests of their own; QA rated them low gaps that share tested branches (QA comment on PR #91).

Corrected after the run: the first version of these two sections was written from the wave summaries only, before the lane comments were read.

### Owner

- Manual fixes: none recorded. The run merged these records itself: tell the session that judges the run of anything you fixed by hand, for the next run's records; each one counts as an intervention.
