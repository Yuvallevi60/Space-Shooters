// scene: MainMenu
// save progress.json: {"gameStats":{"GamesPlayed":1250,"RecordScore":21350,"TotalCoins":86540,"SpentCoins":220,"TotalEnemiesKilled":46800},"playerStats":{"upgradableStats":[{"Name":"Strength","Value":5,"MinValue":1,"MaxValue":5},{"Name":"Defense","Value":5,"MinValue":1,"MaxValue":5},{"Name":"MaxHealth","Value":20,"MinValue":10,"MaxValue":20},{"Name":"HealRate","Value":5,"MinValue":1,"MaxValue":5}],"AutoHealPercent":1,"HeartHealVal":2,"MagnetDuration":15,"ShieldHealth":2,"CoinMinValue":1,"CoinMaxValue":5}}
// save gameSettings.json: {"joystickType":2,"JoystickSpeed":20,"SpawnInterval":4.9,"WorldScale":1}

// The player of these saves has played a lot and bought every upgrade (22 upgrades of 10 coins).
SaveManager.SaveFolder = saves;
UnityEngine.Object.DestroyImmediate(GameManager.Instance.transform.root.gameObject);
GameObject managers = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Managers"));
managers.name = "Managers";
UnityEngine.Object.DontDestroyOnLoad(managers);
// The screen before this one may have left the game paused
Time.timeScale = 1;
