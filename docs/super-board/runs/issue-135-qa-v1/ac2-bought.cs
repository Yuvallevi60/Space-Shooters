// Buys the last upgrade of Max Health and Heal Rate and measures the rows at the highest values.
// The saves are in a temporary folder: the player's real saves are not read or written by these steps.
var saves = System.IO.Directory.CreateDirectory(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "issue-135-bought")).FullName;
System.IO.File.WriteAllText(System.IO.Path.Combine(saves, "progress.json"), "{\"gameStats\":{\"GamesPlayed\":30,\"RecordScore\":900,\"TotalCoins\":40,\"SpentCoins\":200,\"TotalEnemiesKilled\":600},\"playerStats\":{\"upgradableStats\":[{\"Name\":\"Strength\",\"Value\":5,\"MinValue\":1,\"MaxValue\":5},{\"Name\":\"Defense\",\"Value\":5,\"MinValue\":1,\"MaxValue\":5},{\"Name\":\"MaxHealth\",\"Value\":19,\"MinValue\":10,\"MaxValue\":20},{\"Name\":\"HealRate\",\"Value\":4,\"MinValue\":1,\"MaxValue\":5}],\"AutoHealPercent\":1,\"HeartHealVal\":2,\"MagnetDuration\":15,\"ShieldHealth\":2,\"CoinMinValue\":1,\"CoinMaxValue\":5}}");
SaveManager.SaveFolder = saves;
UnityEngine.Object.DestroyImmediate(GameManager.Instance.transform.root.gameObject);
var managers = UnityEngine.Object.Instantiate(UnityEngine.Resources.Load<UnityEngine.GameObject>("Managers"));
managers.name = "Managers";
UnityEngine.Object.DontDestroyOnLoad(managers);
UnityEngine.Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Upgrades);
UnityEngine.Canvas.ForceUpdateCanvases();
var fields = UnityEngine.GameObject.Find("Upgrades Menu").transform.Find("Fields");

// Presses the arrows of Max Health (19 to 20) and Heal Rate (4 to 5), the last upgrade of each
foreach (int row in new[] { 2, 3 })
    fields.GetChild(row).GetComponentInChildren<UnityEngine.UI.Button>().onClick.Invoke();

// Measures the drawn text, in canvas units
UnityEngine.Canvas.ForceUpdateCanvases();
var canvas = fields.GetComponentInParent<UnityEngine.Canvas>().rootCanvas.transform;
System.Func<UnityEngine.Transform, UnityEngine.Vector3, float> x = (t, p) => canvas.InverseTransformPoint(t.TransformPoint(p)).x;
var panel = (UnityEngine.RectTransform)canvas.Find("Background Panel");
var log = new System.Collections.Generic.List<string>();
log.Add("panel left " + x(panel, panel.rect.min).ToString("F1"));
foreach (UnityEngine.Transform row in fields)
{
    var name = row.Find("Name").GetComponent<TMPro.TMP_Text>();
    var value = row.Find("Value").GetComponent<TMPro.TMP_Text>();
    name.ForceMeshUpdate();
    value.ForceMeshUpdate();
    float slider = float.MaxValue;
    foreach (var part in row.Find("Slider").GetComponentsInChildren<UnityEngine.UI.Graphic>())
        slider = UnityEngine.Mathf.Min(slider, x(part.transform, part.rectTransform.rect.min));
    float left = x(name.transform, name.textBounds.min), right = x(name.transform, name.textBounds.max);
    log.Add(name.text + "=" + value.text + ": lines " + name.textInfo.lineCount
        + ", value starts " + x(value.transform, value.textBounds.min).ToString("F1")
        + ", value to name " + (left - x(value.transform, value.textBounds.max)).ToString("F1")
        + ", name to slider " + (slider - right).ToString("F1"));
}
log.Add("progress.json " + System.IO.File.ReadAllText(System.IO.Path.Combine(saves, "progress.json")).Replace("\n", "").Replace(" ", ""));
string result = UnityEngine.Screen.width + "x" + UnityEngine.Screen.height + "\n  " + string.Join("\n  ", log) + "\n";
// The capture script does not print what the steps return, so the numbers go to a file as well
System.IO.File.AppendAllText(System.IO.Path.Combine(saves, "measured.txt"), result);
return result;
