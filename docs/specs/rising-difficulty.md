# Spec: rising difficulty

**Status:** approved by the owner on 2026-12-31. This is a spec, not a card: never pick it up as work.

An experiment. The game has few enemies and mechanics so far, so the values below are starting points, not final balance. Terms are defined in `GLOSSARY.md`.

## Problem and solution
**Problem:** a game feels the same from its first second to its last. Any enemy can appear at once, always at the same interval, so there is no calm start and no growing pressure.

**Solution:** a game starts calm and gets harder the longer it is played. Enemies appear more often (**pace**), and the harder kinds become more common (**mix**). A row in Settings chooses which of the two is active, so each can be judged alone.

## Behavior
| # | Requirement | Checked by |
|---|---|---|
| R1 | The Spawn Interval row and its saved setting are gone. An old settings file that still has it loads without an error, and the other settings keep their values | EditMode test, screenshot |
| R2 | Difficulty follows the playing time of the current game. Paused time does not count, and every new game, Restart included, starts from the beginning | PlayMode test |
| R3 | When pace is active, the interval between enemies shrinks evenly from the starting to the final interval over the rise time, then stays there | EditMode test, PlayMode test |
| R4 | When mix is active, only Chickens appear until the Owl's entry time. The Owl and the Seagull each enter at their own time with the entry odds, rise evenly to their final odds, then stay there. The Chicken takes the rest | EditMode test, PlayMode test |
| R5 | When pace is not active, the interval stays at the starting interval. When mix is not active, the three enemies have equal odds. With both off, the game plays as it does today | EditMode test |
| R6 | Settings has a "Rising Difficulty" dropdown with Off, Pace, Mix and Both, in the place of the removed row. The default is Both. The choice is saved, applies from the next game, and goes back to Both with the Default button or when the saved value is invalid | EditMode test, PlayMode test |
| R7 | The Settings page is readable, with nothing touching or covered, at 16:9 and 20:9 | Screenshots |
| R8 | Nothing about difficulty is shown during a game | Screenshot |
| R9 | The start feels calm, the end feels dangerous, and the owner can say what pace and mix each add | The owner playing |

## Tunable values
All are changed in Unity, without code.

| Value | Start | Sensible range |
|---|---|---|
| Starting interval | 3 s | 1.5 to 5 s |
| Final interval | 0.5 s | 0.3 to 1.5 s |
| Rise time of the pace | 5 min | 2 to 10 min |
| Owl: entry time, entry odds | 0:30, 8% | 0:00 to 2:00, 0 to 20% |
| Owl: final odds, reached at | 40%, 4:30 | 10 to 50%, 2 to 10 min |
| Seagull: entry time, entry odds | 1:00, 8% | 0:30 to 3:00, 0 to 20% |
| Seagull: final odds, reached at | 40%, 5:00 | 10 to 50%, 2 to 10 min |

The mix with the starting values:

| Time | Chicken | Owl | Seagull |
|---|---|---|---|
| 0:00 to 0:30 | 100% | 0% | 0% |
| 0:30 | 92% | 8% | 0% |
| 1:00 | 80% | 12% | 8% |
| 2:30 | 56% | 24% | 20% |
| 4:30 | 24% | 40% | 36% |
| 5:00 and on | 20% | 40% | 40% |

## Decisions
**Made by the owner**
- Difficulty follows playing time. Score or kills would reward a player who only dodges.
- It rises smoothly up to a ceiling, and the player is not shown a level.
- An enemy's health, strength and defense do not change over time, and their fixed values stay as they are in this feature.
- Both pace and mix are built, and the Settings row chooses between them, so that he can feel what each one adds.
- Spawn Interval is removed. It was made for his own tests, not for players.
- The Owl enters at 0:30 and the Seagull at 1:00, neither before.

**Made by Claude, for the owner to check**
- The starting and final interval and the rise time. The final interval is meant to threaten even a fully upgraded player, who heals 1 health per second.
- The first enemy still appears at once when a game starts, as today.
- The record score is shared by all four choices. Separate records are not worth it for an experiment.
- The interval shrinks evenly in seconds, so the number of enemies per minute grows faster toward the end.
- Whether the Settings row stays for players is decided after the play check.

## Testing
- **One new place:** the rule that takes the playing time and the chosen setting, and gives the interval and the odds. It is plain logic, so R3, R4 and R5 are tested there exactly, with no randomness.
- **Two existing places:** a game played in the real play scene (R2, and that R3 and R4 are really used), and the real Settings page (R1, R6).
- Many save and settings tests use Spawn Interval as their example value. They move to another setting and keep what they prove.

## Out of scope
- Balancing the upgrades. Strength and Defense above 2 have almost no effect today, and this feature does not change that. A separate feature after the play check.
- Enemy speed, new enemies, and a level number on the screen.
- The World Scale setting.
