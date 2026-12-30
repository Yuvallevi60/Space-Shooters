using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// A slider that tells whether a finger or the mouse holds it, so a drag can be saved once, when it ends
public class SettingsSlider : Slider
{
    public bool IsHeld { get; private set; }

    public event Action Released;

    public override void OnPointerDown(PointerEventData eventData)
    {
        // Before the base call: a press on the track changes the value inside it
        Hold(eventData);
        base.OnPointerDown(eventData);
    }

    public override void OnDrag(PointerEventData eventData)
    {
        // A drag can go on with no new press: the page was closed and opened again, or a second finger was lifted
        Hold(eventData);
        base.OnDrag(eventData);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        IsHeld = false;
        Released?.Invoke();
    }

    // For a press that may get no release event, such as when the app goes to the background
    public void EndHold()
    {
        if (!IsHeld)
            return;

        IsHeld = false;
        Released?.Invoke();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        // An inactive object gets no release event
        IsHeld = false;
    }

    // Only the left button moves a slider; a touch counts as the left button
    private void Hold(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            IsHeld = true;
    }
}
