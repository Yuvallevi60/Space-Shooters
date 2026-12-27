using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

// One press or drag of a Settings slider writes the settings file once, when it ends (#43).
// The tests send the pointer and key events that Unity's input module sends, to the sliders of the real MainMenu.
[Category("settings")][Category("saves")]
public class SettingsSliderSaveTests : PlaySceneTest
{
    public enum Row { JoystickSpeed, SpawnInterval, WorldScale }

    private int saves;
    private Row row;
    private Slider slider;
    private TMP_Text label;

    [UnityTest]
    public IEnumerator Drag_WritesOnceOnRelease_AndTheLabelFollowsIt([Values] Row row)
    {
        yield return OpenSettings(row);

        PointerEventData finger = Press(HandlePosition());
        foreach ((float along, float value) in Stops())
        {
            Drag(finger, TrackPosition(along));
            Assert.AreEqual(Shown(value), label.text, "Label during the drag");
            Assert.AreEqual(0, saves, $"Saves during the drag, at {value}");
        }
        Release(finger);

        AssertSavedOnce(LastStop());
    }

    [UnityTest]
    public IEnumerator ClickOnTheTrack_WritesOnceOnRelease([Values] Row row)
    {
        yield return OpenSettings(row);

        PointerEventData finger = Press(TrackPosition(1));
        Assert.AreEqual(Shown(LastStop()), label.text, "Label on the press");
        Assert.AreEqual(0, saves, "Saves before the release");
        Release(finger);

        AssertSavedOnce(LastStop());
    }

    [UnityTest]
    public IEnumerator EachKeyStep_WritesOnce([Values] Row row)
    {
        yield return OpenSettings(row);

        KeyStep(MoveDirection.Right);
        Assert.AreEqual(1, saves, "Saves after the first step");
        KeyStep(MoveDirection.Left);
        Assert.AreEqual(2, saves, "Saves after the second step");
    }

    [UnityTest]
    public IEnumerator DragBackToTheStartValue_WritesNothing([Values] Row row)
    {
        yield return OpenSettings(row);
        string startValue = label.text;
        Vector2 start = HandlePosition();

        PointerEventData finger = Press(start);
        Drag(finger, TrackPosition(1));
        Assert.AreNotEqual(startValue, label.text, "The drag did not move the slider");
        Drag(finger, start);
        Release(finger);

        Assert.AreEqual(startValue, label.text);
        Assert.AreEqual(0, saves);
    }

    [UnityTest]
    public IEnumerator PressOnTheHandle_WritesNothing([Values] Row row)
    {
        yield return OpenSettings(row);

        Release(Press(HandlePosition()));

        Assert.AreEqual(0, saves);
    }

    [UnityTest]
    public IEnumerator BackDuringADrag_WritesOnce_AndSavingWorksAfterReopening([Values] Row row)
    {
        yield return OpenSettings(row);

        Drag(Press(HandlePosition()), TrackPosition(1));
        GameManager.Instance.HandleEscape();
        Assert.IsFalse(slider.isActiveAndEnabled, "Back did not close Settings");
        AssertSavedOnce(LastStop());

        yield return ShowSettings();
        Assert.AreEqual(1, saves, "Saves after opening Settings again");

        PointerEventData finger = Press(HandlePosition());
        Drag(finger, TrackPosition(0.5f));
        Drag(finger, TrackPosition(0));
        Assert.AreEqual(1, saves, "Saves during the next drag");
        Release(finger);
        Assert.AreEqual(2, saves, "Saves after the next drag");

        KeyStep(MoveDirection.Right);
        Assert.AreEqual(3, saves, "Saves after the next key step");
    }

    // The input module keeps sending the drag of a finger that stayed down while the page was closed
    [UnityTest]
    public IEnumerator DragThatGoesOnAfterReopening_WritesOnceOnRelease([Values] Row row)
    {
        yield return OpenSettings(row);
        PointerEventData finger = Press(HandlePosition());
        Drag(finger, TrackPosition(1));
        GameManager.Instance.HandleEscape();
        yield return ShowSettings();
        saves = 0;

        Drag(finger, TrackPosition(0.5f));
        Drag(finger, TrackPosition(0));
        Assert.AreEqual(0, saves, "Saves during the drag");
        Release(finger);

        Assert.AreEqual(1, saves, "Saves after the release");
    }

    private IEnumerator OpenSettings(Row row)
    {
        WriteSave("gameSettings.json", "{\"joystickType\":0,\"JoystickSpeed\":12.0,\"SpawnInterval\":2.5,\"WorldScale\":2.0}");
        CreateManagers();
        saves = 0;
        Func<GameSettings, bool> save = GameManager.Instance.saveGameSettings;
        GameManager.Instance.saveGameSettings = settings =>
        {
            saves++;
            return save(settings);
        };
        yield return LoadMainMenu();
        yield return ShowSettings();

        this.row = row;
        Transform fields = GameObject.Find("Settings Menu").transform.Find("Fields");
        (string name, string labelName) = row switch
        {
            Row.JoystickSpeed => ("Joystick Speed", "Value Text"),
            Row.SpawnInterval => ("Spawn Interval", "Value Name"),
            _ => ("World Scale", "Value Text")
        };
        slider = fields.Find(name + "/Slider").GetComponent<Slider>();
        label = fields.Find(name + "/" + labelName).GetComponent<TMP_Text>();
        Assert.AreEqual(0, saves, "Opening Settings saved");
    }

    // Returns once the page has run its Start and its layout
    private static IEnumerator ShowSettings()
    {
        UnityEngine.Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
        yield return null;
        yield return null;
    }

    // Points along the track (0..1) and the value the player gets there
    private (float along, float value)[] Stops() => row switch
    {
        Row.JoystickSpeed => new[] { (0.2f, 8f), (0.6f, 14f), (1f, 20f) },
        Row.SpawnInterval => new[] { (0.2f, 1.1f), (0.6f, 3f), (1f, 5f) },
        _ => new[] { (0f, 1f), (0.5f, 2f), (1f, 3f) }
    };

    private float LastStop() => Stops()[2].value;

    // The spawn row shows its value with the unit, seconds
    private string Shown(float value) => row == Row.SpawnInterval ? $"{value} s" : value.ToString();

    private void AssertSavedOnce(float value)
    {
        Assert.AreEqual(1, saves, "Saves");
        GameSettings saved = JsonUtility.FromJson<GameSettings>(File.ReadAllText(Path.Combine(SaveManager.SaveFolder, "gameSettings.json")));
        float savedValue = row switch
        {
            Row.JoystickSpeed => saved.JoystickSpeed,
            Row.SpawnInterval => saved.SpawnInterval,
            _ => saved.WorldScale
        };
        Assert.AreEqual(value, savedValue, 1e-5f, "Value in the settings file");
    }

    private Vector2 HandlePosition() => ScreenPosition(slider.handleRect, 0.5f);

    private Vector2 TrackPosition(float along) => ScreenPosition((RectTransform)slider.handleRect.parent, along);

    private static Vector2 ScreenPosition(RectTransform area, float along)
    {
        Rect rect = area.rect;
        // The menu canvas is an overlay, so it has no camera
        return RectTransformUtility.WorldToScreenPoint(null,
            area.TransformPoint(new Vector2(Mathf.Lerp(rect.xMin, rect.xMax, along), rect.center.y)));
    }

    private PointerEventData Press(Vector2 position)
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

    private void Drag(PointerEventData finger, Vector2 position)
    {
        finger.position = position;
        ExecuteEvents.Execute(slider.gameObject, finger, ExecuteEvents.dragHandler);
    }

    private void Release(PointerEventData finger)
    {
        ExecuteEvents.Execute(slider.gameObject, finger, ExecuteEvents.pointerUpHandler);
    }

    private void KeyStep(MoveDirection direction)
    {
        ExecuteEvents.Execute(slider.gameObject, new AxisEventData(EventSystem.current) { moveDir = direction }, ExecuteEvents.moveHandler);
    }
}
