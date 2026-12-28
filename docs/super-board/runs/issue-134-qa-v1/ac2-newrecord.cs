// Opens the Game Over menu with a new record and puts a pure white sprite in the world behind its whole title, for super-board-unity-capture.py.
EventManager.Instance.ScoreChanged(10);
GameManager.Instance.GameOver();
UnityEngine.Time.timeScale = 0;
UnityEngine.Canvas.ForceUpdateCanvases();
var title = System.Linq.Enumerable.Single(UnityEngine.Object.FindObjectsByType<TMPro.TMP_Text>(UnityEngine.FindObjectsSortMode.None), t => t.text == "Game Over");
title.ForceMeshUpdate();
var cam = UnityEngine.Camera.main;
var uiCam = title.canvas.renderMode == UnityEngine.RenderMode.ScreenSpaceOverlay ? null : title.canvas.worldCamera;
var b = title.textBounds;
var a = cam.ScreenToWorldPoint((UnityEngine.Vector3)UnityEngine.RectTransformUtility.WorldToScreenPoint(uiCam, title.transform.TransformPoint(b.min)) + UnityEngine.Vector3.forward * 10f);
var z = cam.ScreenToWorldPoint((UnityEngine.Vector3)UnityEngine.RectTransformUtility.WorldToScreenPoint(uiCam, title.transform.TransformPoint(b.max)) + UnityEngine.Vector3.forward * 10f);
var tex = UnityEngine.Texture2D.whiteTexture;
var white = new UnityEngine.GameObject("QA White").AddComponent<UnityEngine.SpriteRenderer>();
white.sprite = UnityEngine.Sprite.Create(tex, new UnityEngine.Rect(0, 0, tex.width, tex.height), new UnityEngine.Vector2(0.5f, 0.5f), tex.width);
white.sortingOrder = 30000;
white.transform.position = (a + z) / 2f;
white.transform.localScale = new UnityEngine.Vector3((z.x - a.x) * 1.3f, (z.y - a.y) * 1.8f, 1f);
return "Game Over menu with a new record open, white behind the title, canvas=" + title.canvas.renderMode + " white=" + white.transform.localScale + " at " + white.transform.position;
