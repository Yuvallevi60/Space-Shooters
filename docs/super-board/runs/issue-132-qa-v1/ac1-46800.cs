// Opens the Stats page with 46800 enemies killed.
// Changes the stats in memory only: nothing is saved.
var stats = GameManager.Instance.gameStats;
stats.GamesPlayed = 1250; stats.RecordScore = 21350; stats.TotalCoins = 86540; stats.SpentCoins = 220; stats.TotalEnemiesKilled = 46800;
var menu = UnityEngine.Object.FindFirstObjectByType<MenuHandler>();
menu.ShowMenu((int)MenuHandler.MenuState.Stats);
UnityEngine.Canvas.ForceUpdateCanvases();
return "stats open";
