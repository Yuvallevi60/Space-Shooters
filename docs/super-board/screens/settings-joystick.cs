// area: settings
// scene: MainMenu
// active: Dropdown List
UnityEngine.Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
// The list can open only after the Start of the page's objects
UnityEngine.Object.FindFirstObjectByType<TMPro.TMP_Dropdown>().Invoke("Show", 0.5f);
