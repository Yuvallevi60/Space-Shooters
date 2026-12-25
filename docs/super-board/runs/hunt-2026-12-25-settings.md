# Bug search 2026-12-25-settings

Code: `61f5f7ea0` · areas: settings, upgrades, menus · 7 more wait for a later search
Cost: 3% of the weekly plan, 13.0M tokens

## Cards that wait for the owner
- #137 🐛 [bug] settings: a higher Spawn Rate spawns fewer enemies · comment `approve D1 D2` first
- #138 🐛 [bug] settings: a slider press is lost when the app is left
- #139 🐛 [bug] settings: a failed save is not retried for the same value
- #140 🐛 [bug] upgrades: Defense above 2 never lowers any damage · comment `approve D1 D2` first
- #141 🐛 [bug] shield bar: a touch on it blocks steering, shows false health
- #142 🐛 [bug] game over: last coins and score shown but never saved · comment `approve D1` first

## Proven, without a card
- S7: After one click on the Shoot button, every press of Space fires two shots. `SpaceAfterShootButtonTests.Space_AfterAClickOnTheShootButton_FiresNoSecondShotThroughTheButton` fails: Space also pressed the Shoot button: a second shot beside the one of PlayerController Expected: 1 But was: 2 ([proof](hunt-2026-12-25-settings/S7)). checked, not opened: No card opened. The proof and the draft (61eb867e6d16) passed every check with no findings, but open returned exit 5: 10 found cards wait in Backlog, the limit (hunt.max_waiting). Checked by reading the code, without running the test. Shoot Button has Navigation Automatic, so a…

## Already known
- S8 (menus, rare): From 10,000 coins in one game the HUD coin counter breaks its number over two lines. open issue: Same cause and place: Money Text in PlayScene.unity has wrapping on in a 90-unit box at font size 36, so five digits break into two lines from 10000 coins. (#130)

## Considered and left out
- settings: joystickType 'Fixed' or an unknown number in the file: Settings shows Floating while the game uses something else, and Repair does not fix it. Only an edited or damaged file can hold it: the page writes only Floating or Dynamic, and a missing field gets the default Dynamic.
- settings: A fractional JoystickSpeed or WorldScale (12.5) is shown rounded while the game uses the fraction. Only an edited file can hold it: both sliders use whole numbers, and Repair keeps the range.
- settings: The app goes to the background in the middle of a moving slider drag. Prevented: on focus loss Unity's input module sends the release to a pointer that is dragging, and that release saves. Only a press that has not moved is missed, which is the second suspicion.
- settings: Back closes the page during a drag, or the page is opened again with the finger still down. Prevented by SettingsMenu.OnDisable and by Hold in OnDrag, and already covered by SettingsSliderSaveTests.
- settings: A second finger presses Reset or another slider while the first holds a slider. No wrong result: each save writes all settings, a further drag marks itself held again, and its release saves what is shown.
- settings: Setting the slider ranges in Start could call the change handlers and overwrite the saved settings. Prevented by SetRangeWithoutNotify, which clamps without a call before it narrows the range; checked against Unity's Slider source and covered by SettingsMenuTests.
- settings: Spawn Rate rounding could differ between the slider, the file and Repair and cause extra writes or warnings. Prevented: the page and Repair use the same RoundSpawnRate, and the saved float loads back as the same value. The 0.49 key step also rounds and clamps correctly at both ends.
- settings: When the settings file could not be read at start, changes in Settings are not saved in that session. Intended by the code to protect the unread file (unreadPaths and its log message), and Reset gives it up on purpose; covered by UnreadableSaveTests.
- settings: Back with the Joystick Type list open closes the whole Settings page and not only the list. A design choice: no text or code says that Back closes only the list, and no setting is lost.
- settings: The joystick mode set by PlayerController.Start could be undone by VariableJoystick.Start. Prevented: VariableJoystick.Start applies its current joystickType again, so both orders end in the chosen mode.
- settings: Settings saved in the WebGL build might not reach the browser's storage. Prevented: the WebGL template sets autoSyncPersistentDataPath to true.
- upgrades: Strength upgrades from 2 to 5 do not lower the number of shots needed to kill any enemy. With the prefab values every enemy already dies from one shot at Strength 2 (Owl takes 6 of 4 health, Seagull 5 of 4). Unlike Defense, the damage dealt and the popup number do rise with every level, so the upgrade works as coded; how much health enemies have is balance, which PROJECT.md leaves to t…
- upgrades: The upgrade button stays pressable and gives no message when the stat is at its maximum or the coins are not enough. TryUpgrade refuses correctly and takes no coins, and existing tests check both cases. A disabled button or a message is a missing feature.
- upgrades: Reset on the Stats page also erases the bought upgrades, with no confirmation. ResetGameStats does it on purpose and PurchaseSaveTests expects Strength back at 1. A confirmation is a missing feature.
- upgrades: A purchase after a failed read of progress.json is not saved and is gone after a restart. Deliberate: SaveManager protects the unread file and logs it, and UnreadableSaveTests checks a purchase in this state.
- upgrades: The coin total would show as 1E+07 and later stop counting exactly, because TotalCoins is a float. It needs ten million coins. A coin is worth 1 to 5 (3 on average), so that is over three million collected coins, a state that no player can bring about by playing.
- upgrades: Closing and opening the Upgrades page in one frame would leave duplicate rows, because Destroy in OnDisable is deferred. The buttons for the two steps are on pages that are never active together, so one frame cannot hold both presses. The old rows would also be gone at the end of that frame.
- upgrades: A Strength upgrade might not reach shots that were pooled in an earlier game, because the multiplier is applied once in ShotController.Start. PoolManager and its shots live in PlayScene only and are destroyed with it, and upgrades can only be bought in MainMenu, so every game creates new shots with the current Strength.
- upgrades: A purchase in the WebGL build might be lost on a page refresh, because Unity 6 does not sync files to the browser by default. Prevented: Assets/WebGLTemplates/SpaceShooters/index.html sets autoSyncPersistentDataPath to true, and ProjectSettings uses that template.
- menus: The main Health Bar slider is interactable too, so a touch could change the shown player health. Prevented by the scene: the Variable Joystick covers it (full height, width minus 130 units) and is a later sibling, so it gets the press.
- menus: The label of the Restart button is 'Restart' plus an empty line, so it may sit too high in the button. Layout only, which counts as a bug in a screen tour and not in a code search. I could not tell from the code whether TextMesh Pro counts the trailing line when it centers.
- menus: To Main Menu pressed right after Restart hides the Game Over menu although ReturnToMenu refuses. Harms nobody: PlayScene is already loading and replaces the screen on the next frame. RestartTests cover the state.
- menus: Continue and End Game, or End Game twice, pressed in the same frame. Prevented by GameManager: Resume refuses when not Paused, and GameOver returns silently the second time, so the game is counted once.
- menus: A heart picked up in the same physics step after the deadly hit fills the health bar of a dead player. Harms nobody: the game is over and saved, and only the bar behind the Game Over menu looks slightly fuller.
- menus: Android Back pressed between Play and the load of PlayScene quits the game. The state is still Menu for that one frame, and Back on the main menu is meant to quit (BackButtonTests).
- menus: The game does not pause when the app goes to the background, and has no on-screen pause button. A missing feature: no text or code promises either one.
- menus: A reused damage popup could keep the old text, pile up its offset or be released twice. Prevented by the code: Spawn sets the position before OnEnable, SetDamageText runs in the same frame, and PooledObject.isReleased blocks a second release.
- menus: The shield's HealthBar gets a value before PlayerShield.Awake has set the maximum. Prevented by the order in Activate: SetActive(true) runs Awake, which sets the maximum, before UpdateHealth fills the bar.
- menus: The New Record text could show a stale value or miss its event because the Game Over menu is inactive. Prevented by the code: GameOverMenuHandler is on its own active object, and RecordBreak(true or false) is raised in every game over before the menu opens.
