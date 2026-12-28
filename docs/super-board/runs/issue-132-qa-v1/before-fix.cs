// Opens the Stats page with 46800 enemies killed, in the layout from before the fix.
// Changes the stats in memory only: nothing is saved.
var stats = GameManager.Instance.gameStats;
stats.GamesPlayed = 1250; stats.RecordScore = 21350; stats.TotalCoins = 86540; stats.SpentCoins = 220; stats.TotalEnemiesKilled = 46800;
var menu = UnityEngine.Object.FindFirstObjectByType<MenuHandler>();
menu.ShowMenu((int)MenuHandler.MenuState.Stats);
var page = UnityEngine.GameObject.Find("Stats Menu").transform;
var fields = (UnityEngine.RectTransform)page.Find("Fields");
// The layout before the fix: the three values that the PR changes in MainMenu.unity
fields.anchoredPosition = new UnityEngine.Vector2(-108f, -12.5f);
fields.sizeDelta = new UnityEngine.Vector2(-388.6375f, -134.99979f);
var content = (UnityEngine.RectTransform)fields.Find("Content");
content.anchoredPosition = new UnityEngine.Vector2(1f, content.anchoredPosition.y);
UnityEngine.Canvas.ForceUpdateCanvases();
return "stats open";
