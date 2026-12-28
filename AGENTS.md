# AGENTS.md

<!-- super-board:begin v0.22.3 (managed; edits inside are overwritten on upgrade) -->
## Super Board

Board: Backlog · Ready · Building · QA · Review · Blocked · Done. Labels route: `qa` skips Building · `bug`, `feature`, none → built first.

| When | Use | NEVER |
|---|---|---|
| Set up / repair the board | `/super-board:super-board onboard` | DON'T hand-edit config mid-run |
| Check tickets before a run · complete raw Backlog cards · search for bugs | `/super-board:super-board lint` · `prepare` · `hunt [area]` | NEVER run with AC-less tickets · NEVER hunt during a run · NEVER move a card to Ready: the owner does |
| Drain the board | `/super-board:super-board run` | NEVER build, test or merge from the orchestrator |
| Board state · halt · release | `/super-board:super-board status` · `stop` · `release` | NEVER merge the release PR: the owner does |
| Build one ticket | `/super-board:super-build` | Work in the main checkout; NEVER create a worktree (ADR 0009) |
| QA a branch | `/super-board:super-qa` | NEVER mark QA pass without evidence |
| Review a PR, merge | `/super-board:super-review` | NEVER `gh pr merge` direct — merge gate only |
| Commit, pull, push this branch | `/super-board:git-sync` | NEVER force push or rebase shared history |

| Rule | Value |
|---|---|
| Config | `.claude/super-board/configs/<slug>.json` |
| Isolation | 1 card at a time · main checkout · 1 branch per card |
| Merge | auto for normal changes · money, auth, destructive schema (DROP/TRUNCATE/RENAME) → human · PR > 400 changed lines → human |
| Migrations | additive → robot migrates allowed DBs only · live DB ALWAYS → 🙋 needs you |
| Blocked card | block-template comment · last line `blocked-by:` · 🙋 = needs you · ⚠️ decision on a card: built only after the owner comments `approve D1`, NEVER write that comment |
| Secrets | NEVER read `.env`; key names via `super-board-env-check.sh` |

## Unity (super-board)

- The factory owns the main checkout and the Editor during a run. NEVER create a worktree (ADR 0009).
- Drive the Editor through `unity-pipeline`. Compile and run tests through the open Editor with `super-board-unity-verify.py`. NEVER `batchmode`: Unity locks the project folder.
- NEVER add an `.asmdef` inside a card unless the card says so.
- The PR size cap counts code only: `.cs`, `.asmdef`, shaders, text config. `.meta`, `.unity`, `.prefab`, `.asset` and evidence files are excluded.
- Screenshot evidence comes from `super-board-unity-capture.py`.

## Writing (super-board)

| Thing | Format → `skills/super-board/references/writing-standard.md` in the factory plugin (`super-board-root.sh` prints its folder) |
|---|---|
| Commit, PR title | `<emoji> [type] scope: subject` + short bullets · ✨ feat 🐛 fix 🔧 chore ♻️ refactor 🧪 test 📝 docs |
| PR body | blocks: status · Problem · Solution · AC + proof · history · Before\|After · Risk — `super-board-pr-body.sh` |
| Ticket | Problem · Context · Fix · Decisions · AC · Risk · Blocked by → `docs/agents/issue-tracker.md` |
| Comment | `[role] [label] status` · Did · ✅ Done · ❌ Not done · Next · ≤ 8 lines |
| PR author notes | file + critical inline review comments: Purpose · What changed · Why it matters → `pr-author-notes.md` |

- NEVER chain steps with arrows. One step per line, lettered under Where.
- NEVER link screenshots. Embed a raw URL pinned to a sha.
- DON'T repeat file lists in status comments. DON'T write "Not verified" or "Next" in a PR body.
<!-- super-board:end -->

## System findings

A problem in the factory itself (super-board, its hooks and skills, the Unity adapter), not in the game, is a system finding.

- Search the open issues in `Yuvallevi60/game-studio-system` first. If one matches, add a comment with the new evidence.
- Otherwise open an issue there with `gh issue create -R Yuvallevi60/game-studio-system`, labeled `finding` (something broke, was missing or misbehaved) or `idea` (an improvement not caused by a failure).
- The body has five parts: What happened, Where, Evidence, Local workaround, Suggestion.
- When a card run opens or comments on a finding issue, the issue also has:
  - a severity line: `**Severity:** high | medium | low`, and why in a few words. High = a run can do the wrong thing with no sign, or lose work. Medium = it costs a round, a stop or much time. Low = the rest.
  - a link to the run record: `https://github.com/Yuvallevi60/Space-Shooters/blob/staging/docs/super-board/runs/<date>-<slug>.md`. It opens once the records PR is merged.
- A local patch to a super-board file is committed in this repo and linked from its finding issue: an upgrade overwrites it.
- At the end of a run, check the manifest and the comments, and make sure every system problem has an issue.
