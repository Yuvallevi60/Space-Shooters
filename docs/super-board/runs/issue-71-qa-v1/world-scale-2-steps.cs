// AC2: start the game again at World Scale 2 and push the ship into the top right corner.
// The setting changes only in memory, and the saves are in the capture's temp folder.
System.Collections.IEnumerator Corner()
{
    GameManager.Instance.gameSettings.WorldScale = 2;
    UnityEngine.SceneManagement.SceneManager.LoadScene("PlayScene");
    yield return null;
    yield return new UnityEngine.WaitForSecondsRealtime(1f);
    Player.Instance.ActivateShield();
    Player.Instance.transform.position = new UnityEngine.Vector3(1000f, 1000f, 0f);
    yield return null;
    yield return new UnityEngine.WaitForEndOfFrame();
    var cam = UnityEngine.Camera.main;
    var b = Boundaries.Instance;
    UnityEngine.Vector3 min = cam.ViewportToWorldPoint(UnityEngine.Vector3.zero), max = cam.ViewportToWorldPoint(UnityEngine.Vector3.one);
    string line = $"world-scale-2 screen={UnityEngine.Screen.width}x{UnityEngine.Screen.height} left={b.LeftX} right={b.RightX} top={b.TopY} bottom={b.BottomY} viewMin={min.x},{min.y} viewMax={max.x},{max.y} ship={Player.Instance.GetComponent<UnityEngine.SpriteRenderer>().bounds.max}";
    System.IO.File.AppendAllText(System.IO.Path.Combine(SaveManager.SaveFolder, "measured.txt"), line + "\n");
}
GameManager.Instance.StartCoroutine(Corner());
return "restarting at World Scale 2";
