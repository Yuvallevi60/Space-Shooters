// AC1: with a shield, holds a drag to the right that starts on the shield bar, for super-board-unity-capture.py.
UnityEngine.Object.FindFirstObjectByType<SpawnManager>().CancelInvoke();
foreach (var enemy in UnityEngine.Object.FindObjectsByType<Enemy>(UnityEngine.FindObjectsSortMode.None))
    UnityEngine.Object.DestroyImmediate(enemy.gameObject);
Player.Instance.ActivateShield();
UnityEngine.Canvas.ForceUpdateCanvases();
var bar = UnityEngine.GameObject.Find("Shield Health Bar").GetComponent<HealthBar>();
var rect = (UnityEngine.RectTransform)bar.transform;
var finger = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
finger.position = finger.pressPosition = rect.TransformPoint(new UnityEngine.Vector3(
    UnityEngine.Mathf.Lerp(rect.rect.xMin, rect.rect.xMax, 0.25f), rect.rect.center.y));
var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
UnityEngine.EventSystems.EventSystem.current.RaycastAll(finger, hits);
finger.pointerCurrentRaycast = finger.pointerPressRaycast = hits[0];
var target = hits[0].gameObject;
finger.pointerPress = UnityEngine.EventSystems.ExecuteEvents.ExecuteHierarchy(target, finger, UnityEngine.EventSystems.ExecuteEvents.pointerDownHandler);
finger.pointerDrag = UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IDragHandler>(target);
finger.position += UnityEngine.Vector2.right * UnityEngine.Screen.width * 0.04f;
UnityEngine.EventSystems.ExecuteEvents.Execute(finger.pointerDrag, finger, UnityEngine.EventSystems.ExecuteEvents.dragHandler);
return "press taken by " + finger.pointerPress.name + ", bar " + bar.slider.value + "/" + bar.slider.maxValue + ", ship x " + Player.Instance.transform.position.x;
