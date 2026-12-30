// AC2: move the real slider of the row to 0.6. Saves go to a temp folder first: moving the slider saves the settings
SaveManager.SaveFolder = System.IO.Directory.CreateDirectory(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "space-shooters-capture")).FullName;
UnityEngine.Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
var slider = UnityEngine.GameObject.Find("Settings Menu").transform.Find("Fields/Spawn Interval/Slider").GetComponent<UnityEngine.UI.Slider>();
slider.value = 0.6f;
// The handler that MainMenu.unity wires on the slider, and the file that the move saved
string line = $"screen={UnityEngine.Screen.width}x{UnityEngine.Screen.height} handler={slider.onValueChanged.GetPersistentMethodName(0)} inMemory={GameManager.Instance.gameSettings.SpawnInterval} file={System.IO.File.ReadAllText(System.IO.Path.Combine(SaveManager.SaveFolder, "gameSettings.json"))}";
System.IO.File.AppendAllText(System.IO.Path.Combine(SaveManager.SaveFolder, "measured-145.txt"), line + "\n");
return line;
