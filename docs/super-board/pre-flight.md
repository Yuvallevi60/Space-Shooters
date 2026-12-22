# super-board pre-flight

Checked by `super-board lint` for the active-pipeline cards: #4 (2026-12-08), #13 (2026-12-09), #26 (2026-12-12), #18 (2026-12-13), #38 (2026-12-13), #42 (2026-12-13), #48 (2026-12-14), #54 (2026-12-14), #34 (2026-12-15), #39 (2026-12-15), #50 (2026-12-15), #70 (2026-12-16), #75 (2026-12-20), #43 (2026-12-20), #97 (2026-12-21), #98 (2026-12-21).

## 🔑 Credentials the loop will need
- [✓] None. The game is offline: no API keys, logins or env values.

## 🛠 Tools the loop will need
- [✓] gh CLI authenticated, with project scope (verified)
- [✓] Unity 6000.3.29f1 at `D:/Unity/Hub/Editor/6000.3.29f1/Editor/Unity.exe` (verified; `super-board-unity-verify.py` drives the Editor open on the main checkout)
- [✓] git 2.47, Python 3.12 (`python3`), Node 22, jq 1.8 (verified)

## 🌐 Environment
- [✓] No target URL: the board works on the repo only (`target.type: repo`)
- [✓] No `.env` needed

## Not checkable by the loop
- Android frame rate on a real device (#4): the owner checks it on a phone after merge.
- The Restart race in a running game (#38): proven by EditMode tests only; the PlayMode test is #39.
- Shots still show, hide and clear their trail after #48: checked by the Reviewer in the diff only; the PlayMode tests are #50.
- Android Back on a real phone (#70): the tests call the Back handling directly; the owner checks it after merge.
- The smaller menu text and controls at 20:9 (#75): the owner judges them on a real phone after merge.
- A slider drag by finger, and Android Back during it (#43): the tests send the events directly; the owner checks it on a phone after merge.
- Score and coin counters on a real phone after #97: the owner plays one full game after merge (the card's `[owner]` criterion).
