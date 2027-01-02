# Spec: rising difficulty

**Status:** approved by the owner on 2026-12-31, and cut down to pace only on 2027-01-02. This is a spec, not a card: never pick it up as work.

An experiment. The game has few enemies and mechanics so far, so the values below are starting points, not final balance. Terms are defined in `GLOSSARY.md`.

## Problem and solution
**Problem:** a game feels the same from its first second to its last. Enemies always appear at the same interval, so there is no growing pressure.

**Solution:** enemies appear more often the longer a game is played (**pace**). It is always on, with no choice in Settings. Which enemies appear stays as it is today.

## Behavior
| # | Requirement | Checked by |
|---|---|---|
| R1 | The Spawn Interval row and its saved setting are gone. An old settings file that still has it loads without an error, and the other settings keep their values | EditMode test, screenshot |
| R2 | Difficulty follows the playing time of the current game. Paused time does not count, and every new game, Restart included, starts from the beginning | PlayMode test |
| R3 | The interval between enemies shrinks evenly from the starting to the final interval over the rise time, then stays there | EditMode test, PlayMode test |
| R7 | The Settings page is readable, with nothing touching or covered, at 16:9 and 20:9 | Screenshots |
| R8 | Nothing about difficulty is shown during a game | Screenshot |
| R9 | The start feels calm, and the end feels dangerous | The owner playing |

R4, R5 and R6 described the mix and the Settings row. They were removed on 2027-01-02, and their numbers are not used again.

## Tunable values
All are changed in Unity, without code.

| Value | Start | Sensible range |
|---|---|---|
| Starting interval | 3 s | 1.5 to 5 s |
| Final interval | 0.5 s | 0.3 to 1.5 s |
| Rise time of the pace | 5 min | 2 to 10 min |

## Decisions
**Made by the owner**
- Difficulty follows playing time. Score or kills would reward a player who only dodges.
- It rises smoothly up to a ceiling, and the player is not shown a level.
- An enemy's health, strength and defense do not change over time, and their fixed values stay as they are in this feature.
- Only pace is built, and it is always on. The first version also had a mix, where harder enemies become more common, and a Settings row to choose between the two. The owner removed both on 2027-01-02 to keep the feature lean.
- Spawn Interval is removed. It was made for his own tests, not for players.
- The three enemies keep equal odds from the start of a game. A Seagull can still be the first enemy.

**Made by Claude, for the owner to check**
- The starting and final interval and the rise time. The final interval is meant to threaten even a fully upgraded player, who heals 1 health per second.
- The first enemy still appears at once when a game starts, as today.
- The interval shrinks evenly in seconds, so the number of enemies per minute grows faster toward the end.
- To compare with the game without pace, the owner sets the final interval in Unity to the starting one.
- `SpawnManager` stays the one place that creates enemies, in one coroutine. A later feature can create groups of enemies there.

## Testing
- **One new place:** the rule that takes the playing time and gives the interval. It is plain logic, so R3 is tested there exactly.
- **Two existing places:** a game played in the real play scene (R2, and that R3 is really used), and the real Settings page (R1, R7).
- Many save and settings tests use Spawn Interval as their example value. They move to another setting and keep what they prove.

## Out of scope
- Mix: which enemies appear, and when. An idea for after the play check (#184, closed as not planned).
- Groups of enemies that appear together.
- Balancing the upgrades. Strength and Defense above 2 have almost no effect today, and this feature does not change that. A separate feature after the play check.
- Enemy speed, new enemies, and a level number on the screen.
- The World Scale setting.
