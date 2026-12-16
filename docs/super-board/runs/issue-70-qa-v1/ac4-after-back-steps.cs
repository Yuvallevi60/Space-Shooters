// Opens Settings and the joystick type list, waits until it shows, then presses Back.
System.Collections.IEnumerator OpenThenBack()
{
    GameManager.Instance.quitGame = () => UnityEngine.Debug.LogError("Back quit the game");
    UnityEngine.Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
    yield return null;
    UnityEngine.GameObject.Find("Dropdown").GetComponent<TMPro.TMP_Dropdown>().Show();
    yield return new UnityEngine.WaitForSecondsRealtime(0.5f);
    if (UnityEngine.GameObject.Find("Dropdown List") == null) UnityEngine.Debug.LogError("The list did not open");
    GameManager.Instance.HandleEscape();
}
GameManager.Instance.StartCoroutine(OpenThenBack());
return "running";
