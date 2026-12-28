// Opens the Upgrades page of MainMenu and reports what a press lands on across each arrow.
// Reads only: nothing is bought, so no save file is written.
var menu = UnityEngine.Object.FindFirstObjectByType<MenuHandler>();
menu.ShowMenu((int)MenuHandler.MenuState.Upgrades);
UnityEngine.Canvas.ForceUpdateCanvases();
var fields = UnityEngine.GameObject.Find("Upgrades Menu").transform.Find("Fields");
var log = new System.Collections.Generic.List<string>();
foreach (UnityEngine.Transform row in fields)
{
    var arrow = (UnityEngine.RectTransform)row.GetComponentInChildren<UnityEngine.UI.Button>().transform;
    int own = 0, total = 0;
    var others = new System.Collections.Generic.HashSet<string>();
    for (int x = 1; x <= 9; x++)
    for (int y = 1; y <= 9; y++)
    {
        var local = new UnityEngine.Vector3(
            UnityEngine.Mathf.Lerp(arrow.rect.xMin, arrow.rect.xMax, x / 10f),
            UnityEngine.Mathf.Lerp(arrow.rect.yMin, arrow.rect.yMax, y / 10f), 0);
        var finger = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current)
        {
            position = UnityEngine.RectTransformUtility.WorldToScreenPoint(null, arrow.TransformPoint(local))
        };
        var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
        UnityEngine.EventSystems.EventSystem.current.RaycastAll(finger, hits);
        total++;
        if (hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(arrow)) own++;
        else others.Add(hits.Count > 0 ? hits[0].gameObject.transform.parent.name + "/" + hits[0].gameObject.name : "nothing");
    }
    log.Add("row " + row.GetSiblingIndex() + ": " + own + "/" + total + " points press the arrow" + (others.Count > 0 ? ", others: " + string.Join(" + ", others) : ""));
}
return UnityEngine.Screen.width + "x" + UnityEngine.Screen.height + " " + string.Join("; ", log);
