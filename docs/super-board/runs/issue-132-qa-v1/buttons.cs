// Measures the lines and what a press lands on across each button, 5 frames after the page opens.
// Set the output path at the end before use.
// Opens the Stats page with 999999 in each stat.
// Changes the stats in memory only: nothing is saved.
var stats = GameManager.Instance.gameStats;
stats.GamesPlayed = 999999; stats.RecordScore = 999999; stats.TotalCoins = 999999; stats.SpentCoins = 999999; stats.TotalEnemiesKilled = 999999;
var menu = UnityEngine.Object.FindFirstObjectByType<MenuHandler>();
menu.ShowMenu((int)MenuHandler.MenuState.Stats);
var page = UnityEngine.GameObject.Find("Stats Menu").transform;
var canvas = (UnityEngine.RectTransform)page.GetComponentInParent<UnityEngine.Canvas>().rootCanvas.transform;
var fields = (UnityEngine.RectTransform)page.Find("Fields");
UnityEngine.Canvas.ForceUpdateCanvases();

int start = UnityEngine.Time.frameCount;
UnityEditor.EditorApplication.CallbackFunction probe = null;
probe = () =>
{
if (UnityEngine.Time.frameCount < start + 5) return;
UnityEditor.EditorApplication.update -= probe;
System.Func<UnityEngine.Transform, UnityEngine.Rect, string> span = (t, r) =>
    canvas.InverseTransformPoint(t.TransformPoint(r.min)).x.ToString("F1") + ".." + canvas.InverseTransformPoint(t.TransformPoint(r.max)).x.ToString("F1");
var log = new System.Collections.Generic.List<string>();
log.Add("panel " + span(page.parent, ((UnityEngine.RectTransform)page.parent).rect));
log.Add("Fields " + span(fields, fields.rect));
foreach (var line in fields.GetComponentsInChildren<TMPro.TMP_Text>())
{
    line.ForceMeshUpdate();
    var b = line.textBounds;
    log.Add("'" + line.text + "' " + span(line.transform, new UnityEngine.Rect(b.min, b.size)));
}

// What a press lands on across each button of the page: the wider mask must not cover one
foreach (var button in page.GetComponentsInChildren<UnityEngine.UI.Button>())
{
    var area = (UnityEngine.RectTransform)button.transform;
    int own = 0, total = 0; var others = new System.Collections.Generic.HashSet<string>();
    for (int x = 1; x <= 9; x++)
    for (int y = 1; y <= 9; y++)
    {
        var local = new UnityEngine.Vector3(
            UnityEngine.Mathf.Lerp(area.rect.xMin, area.rect.xMax, x / 10f),
            UnityEngine.Mathf.Lerp(area.rect.yMin, area.rect.yMax, y / 10f), 0);
        var finger = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current)
        {
            position = UnityEngine.RectTransformUtility.WorldToScreenPoint(null, area.TransformPoint(local))
        };
        var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
        UnityEngine.EventSystems.EventSystem.current.RaycastAll(finger, hits);
        total++;
        if (hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(area)) own++; else others.Add(hits.Count > 0 ? hits[0].gameObject.name : "nothing");
    }
    log.Add("button " + button.name + ": " + own + "/" + total + " points press it, others: " + string.Join("+", others));
}

System.IO.File.AppendAllText("PATH/TO/buttons.log", "after " + UnityEngine.Screen.width + "x" + UnityEngine.Screen.height + " " + string.Join("; ", log) + "\n");
};
UnityEditor.EditorApplication.update += probe;
return "ok";
