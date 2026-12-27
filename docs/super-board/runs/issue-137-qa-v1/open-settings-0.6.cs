// Saves go to a temp folder first: moving the slider saves the settings
SaveManager.SaveFolder = System.IO.Directory.CreateDirectory(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "space-shooters-capture")).FullName;
UnityEngine.Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
var slider = UnityEngine.GameObject.Find("Settings Menu").transform.Find("Fields/Spawn Rate/Slider").GetComponent<UnityEngine.UI.Slider>();
slider.value = 0.6f;
