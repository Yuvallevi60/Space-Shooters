using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Base for tests that press and drag a slider of the Settings page, count its saves or leave the app from it.
// A test puts the slider in `slider` once the page has run its Start and its layout.
public abstract class SettingsSliderTest : PlaySceneTest
{
    protected Slider slider;

    // Every try to save the settings since CountSaves, also one that failed
    protected int saves;

    // The screen point of the middle of the handle
    protected Vector2 HandlePosition() => ScreenPosition(slider.handleRect, 0.5f);

    // The screen point along the track of the handle, 0..1
    protected Vector2 TrackPosition(float along) => ScreenPosition((RectTransform)slider.handleRect.parent, along);

    private static Vector2 ScreenPosition(RectTransform area, float along)
    {
        Rect rect = area.rect;
        // The menu canvas is an overlay, so it has no camera
        return RectTransformUtility.WorldToScreenPoint(null,
            area.TransformPoint(new Vector2(Mathf.Lerp(rect.xMin, rect.xMax, along), rect.center.y)));
    }

    // Press, Drag and Release send the pointer events straight to the slider, as the input module does
    protected PointerEventData Press(Vector2 position)
    {
        PointerEventData finger = new PointerEventData(EventSystem.current) { position = position };
        List<RaycastResult> hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(finger, hits);
        Assert.IsNotEmpty(hits, "Nothing gets the press");
        finger.pointerCurrentRaycast = finger.pointerPressRaycast = hits[0];

        GameObject pressed = ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, finger, ExecuteEvents.pointerDownHandler);
        Assert.AreEqual(slider.gameObject, pressed, "The slider does not get the press");
        return finger;
    }

    protected void Drag(PointerEventData finger, Vector2 position)
    {
        finger.position = position;
        ExecuteEvents.Execute(slider.gameObject, finger, ExecuteEvents.dragHandler);
    }

    protected void Release(PointerEventData finger)
    {
        ExecuteEvents.Execute(slider.gameObject, finger, ExecuteEvents.pointerUpHandler);
    }

    // Call after CreateManagers
    protected void CountSaves()
    {
        saves = 0;
        Func<GameSettings, bool> save = GameManager.Instance.saveGameSettings;
        GameManager.Instance.saveGameSettings = settings =>
        {
            saves++;
            return save(settings);
        };
    }

    // What Unity sends when the app goes to the background
    protected static void LeaveApp()
    {
        SendToAll("OnApplicationFocus", false);
        SendToAll("OnApplicationPause", true);
        Assert.IsFalse(EventSystem.current.isFocused, "The event system did not see the focus loss");
    }

    // Unity sends the application messages to every active object
    protected static void SendToAll(string message, bool value)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            foreach (GameObject root in SceneManager.GetSceneAt(i).GetRootGameObjects())
                root.BroadcastMessage(message, value, SendMessageOptions.DontRequireReceiver);
        }
        // The managers are gone once the test has ended
        if (GameManager.Instance != null)
            GameManager.Instance.transform.root.gameObject.BroadcastMessage(message, value, SendMessageOptions.DontRequireReceiver);
    }
}
