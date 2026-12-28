// Opens the Stats page with 999999 in each stat.
// Changes the stats in memory only: nothing is saved.
var stats = GameManager.Instance.gameStats;
stats.GamesPlayed = 999999; stats.RecordScore = 999999; stats.TotalCoins = 999999; stats.SpentCoins = 999999; stats.TotalEnemiesKilled = 999999;
var menu = UnityEngine.Object.FindFirstObjectByType<MenuHandler>();
menu.ShowMenu((int)MenuHandler.MenuState.Stats);
UnityEngine.Canvas.ForceUpdateCanvases();
return "stats open";
