// Opens Settings and the joystick type list, with no Back: the state before the press.
System.Collections.IEnumerator Open()
{
    UnityEngine.Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
    yield return null;
    UnityEngine.GameObject.Find("Dropdown").GetComponent<TMPro.TMP_Dropdown>().Show();
}
GameManager.Instance.StartCoroutine(Open());
return "opening";
