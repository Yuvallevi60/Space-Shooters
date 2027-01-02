# Trial notes: rising difficulty

Lessons from planning this feature by hand, for phase 4 of `Yuvallevi60/game-studio-system`. The spec is [rising-difficulty.md](rising-difficulty.md). Updated at the end of each stage: interview, spec, cards, factory run, play check.

| Stage | State |
|---|---|
| Intake, code and feasibility check | Done, 2026-12-31 |
| Interview | Done, 2026-12-31: 9 questions, one per message |
| Spec | Approved, 2026-12-31 |
| Cards | Opened in Backlog, 2026-12-31: #182, #183, #184 |
| Lint | Done, 2027-01-02: #182 and #183 updated, #184 dropped. The feature is now pace only |
| Factory run | Not started |
| Play check | Not started |

## 1. Intake, code and feasibility check
- No existing issue or card was found. Result: continue. Nothing from outside Unity is needed.
- The useful numbers were in prefabs and scenes, not in the code: enemy health and strength, upgrade price, spawn list. They showed that Strength and Defense above 2 have almost no effect today.
- The numbers were calculated, not measured in Play Mode.

## 2. Interview

### The questions
| # | Question | Answer | Value |
|---|---|---|---|
| 1 | What drives difficulty? | Playing time | Confirmed what the owner already wanted. Could have been a stated assumption |
| 2 | What rises: pace, mix, strength, speed? | Not strength. Undecided between pace and mix | **Changed the result** |
| 3 | Pace, mix or both? | Both, with a choice in the settings | **Changed the result** |
| 4 | Where is the choice made? | One row on the Settings page, default Both | **Changed the result.** Needed because "settings" had two meanings |
| 5 | What does Spawn Interval mean when the pace rises? | Remove it | **Changed the result,** but the question itself was built on a wrong assumption |
| 6 | Is there a ceiling? | Yes | Confirmed the recommendation |
| 7 | Smooth or in steps, and is it shown? | Smooth, not shown | Confirmed the recommendation |
| 8 | Do the enemies' fixed values change? | No, a separate feature | Mostly unnecessary: it nearly followed from the answer to 2 |
| 9 | Which enemies appear when? | Chicken first, Owl at 0:30, Seagull at 1:00 | **Changed the result,** after two corrections |

### Questions that were missing
- **How final is this feature meant to be?** The owner said only after question 9 that it is mainly an experiment and that many things are temporary. Asked first, it would have shortened the interview and lowered the level of detail.
- **Who is each setting for?** Spawn Interval and World Scale look like player settings but are the owner's test tools. This belonged before questions 4 and 5.

### Where the owner corrected Claude
1. Strength that grows over time was recommended. He does not want an enemy's stats to change during a game.
2. Pace and mix together were part of the recommendation. He pointed out that he could not feel which one works, so each must be playable alone.
3. The switches were proposed inside Unity. He wanted them in the settings.
4. Keeping Spawn Interval as the starting point was recommended. He removed it.
5. First mix table: he moved the Owl half a minute earlier.
6. Second mix table: Claude had the Seagull at 4% at 0:30. He expected it only from 1:00. The first table had hidden this, because it had no row before 1:00. Lesson: write the entry time of each enemy, not only sample points.

### What Claude did not know about the game
- Spawn Interval and World Scale were made for the owner's tests, not for players.
- The game is still an experiment, with too few enemies and mechanics to judge the final result. Known gaps, such as Defense upgrades without effect, are accepted for now.

None of this is written in the repo, so reading the code could not have shown it.

### What Claude decided alone
About the feature, all listed in the spec for the owner to check:
- The starting and final interval and the rise time. They were shown in question 6, and the owner did not comment on them.
- The ranges of the tunable values.
- The interval shrinks evenly in seconds.
- With mix off, the three enemies keep equal odds. With pace off, the interval stays at 3 seconds.
- An enemy enters at 8% at once, not from zero.
- The record score is shared by all four choices.
- An invalid saved choice goes back to Both, and a change applies from the next game.
- World Scale is out of scope.

About the process:
- One question per message, although the `grilling` skill asks a whole round. This is the owner's standing preference.
- No throwaway draft: both parts are small and can be switched off.
- Three cards are planned: remove Spawn Interval, then pace with the new row, then mix. The owner approves the list separately.

### Did the glossary and the ADRs help?
- **Glossary:** little so far. The one unclear word, "settings", was solved by a normal question. The owner had to ask what a glossary is and where it sits. To check later: do the cards and the code use its terms?
- **ADRs:** none written. Every decision here is easy to reverse, so none meets the skill's conditions.

## 3. Spec
- The owner asked about Matt Pocock's `to-spec`. It was not used as is: it publishes the spec as an issue labeled `ready-for-agent`, and asks for a very long list of user stories. Taken from it: no second interview, few places to test from, no file paths.
- The owner approved the first draft of the spec and the glossary with no corrections. A known risk: this can mean the interview settled it, or that the text was only accepted. The play check will tell.

## 4. Cards
- Three cards, in order: #182 removes Spawn Interval, #183 adds pace and the Settings row, #184 adds mix. The owner approved the split and the full text with no change.
- **`to-tickets`:** the owner asked whether to use Matt Pocock's skill. Its method fits: thin slices, preparation first, and a list with title, blocked by and what it delivers, approved before anything is opened. Its publishing does not: it applies `ready-for-agent`, it lacks the sections that the board needs, and its "None (can start immediately)" is a form that lint rejects.
- **Double approval:** the difficulty values and the save format were already approved, but the factory builds a ⚠️ decision only after a comment on the card. For the command: decide whether an approved spec can count as that approval.
- **Feature branch:** in the factory of the owner's company, all cards of a feature merge into their own branch, and only the complete branch merges to `staging`. This is an input for the open point of how a half-built feature is kept out of a release. Not used here: only one feature is built at a time, and the factory config has one `base_branch`.
  - For: a feature can be cut into smaller cards, because stopping in the middle leaves nothing half-built on `staging`. The owner can play the whole feature before it gets there.
  - Against: the branch drifts from `staging` the longer the feature takes, and conflicts in Unity scene files are hard to resolve. What the factory needs in order to support it was not checked.
  - It pays off most when several features are built at the same time, or when a release is needed in the middle of one.
- **Session size:** the interview, the spec and the cards filled one session, so lint and the run move to a new one. For the command: this is a natural place to stop and continue.

### Lint, 2027-01-02
The form of the three cards was clean: sections, size, order and the numbers of the tables. Reading the code against the cards found eight problems:

| Card | Problem | Result |
|---|---|---|
| #182 | `PlayScene` stores an interval of 0, which the code hides today | Added to the card |
| #182 | The screens tour still writes the removed setting | Added to the card |
| #183 | "Nothing covered, also with the dropdown open" is impossible: an open list covers the row under it | Gone with the Settings row |
| #183 | Four test files stop the enemies with `CancelInvoke`, which silently does nothing if the timing moves to another mechanism | Became decision D6 |
| #183 | "Late in the rise" had no time and no number | Rewritten with numbers |
| #183 | The screens tour opens the first dropdown it finds, and there would be two | Gone with the Settings row |
| #184 | The test in a real game would pass even if the Owl and the Seagull never appeared | Gone with the card |
| #184 | The README screenshot would show the old default | Gone with the card |

None of them changed a ⚠️ decision. All eight came from the planning. The cards were written from the spec, and were not checked against the tests and the tools that touch the same code.

**What the owner changed at this stage**
- **Pace only.** The mix, the Settings row and #184 were dropped, to keep the feature lean. The owner decided it after the two ways were explained again, with the number of enemies per minute side by side.
- **Who creates the enemies.** The owner asked whether a manager should do it, and about groups of enemies in the future. `SpawnManager` already does, but the explanation given was worded wrongly. The question also changed D6 from `Invoke` to a coroutine: the first reason was only to leave the tests alone.

**Lessons for the command**
- Explain each way with what the player feels and with numbers side by side, before asking which to build. In the interview the owner chose "both" in order to feel the difference, and the cards were written for more than the owner wanted.
- Ask "what is the smallest version worth playing?" in the interview. It was never asked.
- A switch that exists only to compare two options is a sign that the feature may be too big for a first try.
- Present a decision to the owner in three parts: the topic and why a choice is needed, what was chosen, and the alternative. It took three tries: the English text of the cards, then headings with the choice, and only then the full explanation.
- Approving the spec with no corrections did not mean that it was settled. The risk written in section 3 came true.
- Lint belongs before the owner reads the decisions on the cards, and it has to read the code, not only the form.

**To consider, not decided**
- **Small steps for a big idea.** When the owner brings a big idea, the agent proposes to split it into small steps, and to build and play the first one before planning the next. Here the owner made the feature leaner alone, after three cards were already written. The agent never proposed it.
- **A way to change an approved spec.** Cutting the feature meant updating the spec, the glossary and two cards, and closing a third. The plan of phase 4 has no step for this, and a document that still describes the old version could be left behind.
- **A card of its own for each part that may be dropped.** The mix was easy to drop because it had its own card. #183 was almost rewritten, because the Settings row was inside it.
- **Ask in the interview what is expected later:** "what do you already know that you will want to add here?" The question about groups of enemies changed how the feature is built, but came up only at lint. The aim is not to block the future, and not to build it now.
- **Measure the cost of each stage.** No stage was measured so far. Writing down the share of the weekly plan at the start and the end of each stage would show whether planning costs more than building.

## 5. Factory run
Not started. Two cards will run: #182, then #183. To record: cards that came back from QA or Review because of the planning and what was missing, and the cost as a share of the weekly plan.

## 6. Play check
Not started. To record: what the owner changed after playing, and whether pace alone is enough or the mix is worth building.
