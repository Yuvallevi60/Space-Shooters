// Opens each inner page and presses Back on it; the capture shows what is left on screen.
var menu = UnityEngine.Object.FindFirstObjectByType<MenuHandler>();
int quits = 0;
GameManager.Instance.quitGame = () => quits++;
foreach (var page in new[] { MenuHandler.MenuState.Stats, MenuHandler.MenuState.Settings, MenuHandler.MenuState.Upgrades })
{
    menu.ShowMenu((int)page);
    if (UnityEngine.GameObject.Find("Main Menu") != null) throw new System.Exception(page + " did not open");
    GameManager.Instance.HandleEscape();
    if (UnityEngine.GameObject.Find("Main Menu") == null || quits != 0) throw new System.Exception("Back on " + page + ": quits=" + quits);
}
return "quits=" + quits;
