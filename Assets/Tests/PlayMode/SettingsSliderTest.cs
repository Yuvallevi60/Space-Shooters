using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Base for tests that press and drag a slider of the Settings page.
// A test puts the slider in `slider` once the page has run its Start and its layout.
public abstract class SettingsSliderTest : PlaySceneTest
{
    protected Slider slider;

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
}
