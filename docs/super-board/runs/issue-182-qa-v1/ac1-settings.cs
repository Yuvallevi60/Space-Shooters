// Opens the Settings page of MainMenu and reports its rows. Reads only: no setting changes, so no save is written.
UnityEngine.Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
UnityEngine.Canvas.ForceUpdateCanvases();
var names = new System.Collections.Generic.List<string>();
foreach (UnityEngine.Transform row in UnityEngine.GameObject.Find("Settings Menu").transform.Find("Fields")) names.Add(row.name);
return UnityEngine.Screen.width + "x" + UnityEngine.Screen.height + " rows: " + string.Join(", ", names);
