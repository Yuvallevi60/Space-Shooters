# Bug search 2026-12-25-screens

Code: `2ab945df2` · areas: screens
Cost: 2% of the weekly plan, 7.1M tokens

## Cards that wait for the owner
- #130 🐛 [bug] hud: coin counter breaks into two lines at 10000 coins · [image](hunt-2026-12-25-screens/screens/new-record-4x3.png)
- #131 🐛 [bug] upgrades: coin counter covers the HealRate row at 4:3 · [image](hunt-2026-12-25-screens/screens/upgrades-4x3.png)
- #132 🐛 [bug] stats: last digit of Enemies Killed is cut at 16:9 and 4:3 · [image](hunt-2026-12-25-screens/screens/stats-4x3.png)

## Visible flaws that no test can measure
- new-record: The white Game Over title is hard to read when a white enemy stands behind it. The first letters of the title merge with the white chicken behind them; the same happens with the owl on game-over 4x3. The menu's dimming layer is only 28 percent opaque, so enemies stay almost white behind the white text. No layout test can measure it: the text is in front, inside its box and on… · [image](hunt-2026-12-25-screens/screens/new-record-16x9.png)
- upgrades: Two stats are shown by their code names, 'MaxHealth' and 'HealRate', without a space. The player sees internal identifiers: UpgradesMenu shows StatNames, which are also the save keys, while the other pages use normal words such as 'Games Played'. It shows at all three sizes. No layout rule can measure whether a name is proper wording, so the owner decides. · [image](hunt-2026-12-25-screens/screens/upgrades-16x9.png)

## Considered and left out
- screens: hud-shield: the grey shield bar covers the top part of the health bar. On purpose: the scene places a separate 3 unit high bar on the top edge of the 10 unit high health bar, and the health fill stays visible along its full length.
- screens: game-over: 'To Main Menu' almost touches the edges of its button. The text fits: about 150 of the button's 160 units, on one line, at all three sizes. The tight margin is taste.
- screens: game-over, new-record: the health bar is full although the game is over. A player reaches this through End Game in the pause menu, which calls GameOver without damage. After a death, Player.TakeDamage has already set the bar to the empty value.
- screens: hud-shield, pause: a score of six or more digits is wider than its 90 unit box. Harms nobody: wrapping is off on Score Text, the box is invisible, and the number grows to the right into empty space. Five digits already do this in the images and look right.
- screens: hud-shield: no movement joystick is visible on the left. The default joystick type is Dynamic, which is meant to appear only where the player touches.
- screens: hud-shield: there is no pause button on the screen. A missing feature, not a bug: the Android Back button and Escape open the pause menu (GameManager.HandleEscape).
- screens: pause, game-over, new-record: the shoot button stays visible behind the menu. On purpose: the menu is a layer over the dimmed game. PlayerController.Shoot does nothing unless the state is Playing, and the button does not overlap the menu buttons.
- screens: new-record 20x9: 'New Record!!' comes close to the Restart button. They do not touch: a clear gap remains at 20x9, the tightest of the three sizes. The spacing is taste.
- screens: settings-joystick, 16x9 and 20x9: the open Joystick Type list covers the Joystick Speed value and slider. An open dropdown over the content below it is on purpose, and it closes after a choice.
- screens: upgrades, all sizes: the arrow buttons look active when every stat is at its maximum. A press then changes nothing and takes no coins, which UpgradesMenuTests already checks; a greyed-out button is a missing feature.
- screens: upgrades, all sizes: the price of an upgrade is not shown. Missing feature: no text or code of the game promises it.
- screens: stats, 16x9 and 20x9: the Reset button is close under the Enemies Killed line. They do not overlap: the bottom of the list area only meets the top of the button, and the text and the button have a visible gap.
- screens: stats, all sizes: the title 'Game Stats' is about 4 units left of the centre and slightly higher than the other titles. Its text is left-aligned in its box; nothing is cut or covered, so it harms nobody.
- screens: main-menu, all sizes: the Play, Stats and Upgrades buttons are about 5 units right of the panel's centre. A small spacing offset; nothing is cut or covered and all buttons work, so it harms nobody.
- screens: settings, all sizes: the Joystick Speed label almost touches its value 20. There is still a gap between them at every size, and 20 is the largest value the slider allows.
