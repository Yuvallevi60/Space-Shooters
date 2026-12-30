using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

// A setting whose save failed must reach the disk when the player chooses it again and saving works.
// The test sends the pointer events that Unity's input module sends, to a slider of the real MainMenu.
[Category("settings")][Category("saves")]
public class SettingsSaveRetryTests : PlaySceneTest
{
    private const float StartSpeed = 12f;
    private const float ChosenSpeed = 20f;

    private Slider slider;

    [UnityTest]
    public IEnumerator SameValueChosenAgainAfterAFailedSave_ReachesTheDisk()
    {
        WriteSave("gameSettings.json", "{\"joystickType\":0,\"JoystickSpeed\":12.0,\"SpawnRate\":2.5,\"WorldScale\":2.0}");
        CreateManagers();
        yield return LoadMainMenu();
        Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
        yield return null;
        yield return null;
        slider = GameObject.Find("Settings Menu").transform.Find("Fields/Joystick Speed/Slider").GetComponent<Slider>();

        // A folder with the name of the temp file makes the write fail, as a full storage does
        string blocker = Path.Combine(SaveManager.SaveFolder, "gameSettings.json.tmp");
        Directory.CreateDirectory(blocker);
        LogAssert.Expect(LogType.Error, new Regex("could not save 'gameSettings.json'"));
        PointerEventData finger = Press(HandlePosition());
        Drag(finger, TrackPosition(1));
        Release(finger);
        Assert.AreEqual(ChosenSpeed, slider.value, "The drag did not reach the end of the slider");
        Assert.AreEqual(StartSpeed, SpeedOnDisk(), "The save was meant to fail");

        // Saving works again
        Directory.Delete(blocker);
        finger = Press(HandlePosition());
        Drag(finger, TrackPosition(0.5f));
        Assert.AreNotEqual(ChosenSpeed, slider.value, "The drag did not move the slider away");
        Drag(finger, TrackPosition(1));
        Release(finger);
        Assert.AreEqual(ChosenSpeed, slider.value, "The drag did not come back to the end");

        // Close Settings, so a fix may also save there
        GameManager.Instance.HandleEscape();
        Assert.IsFalse(slider.isActiveAndEnabled, "Back did not close Settings");
        yield return null;

        Assert.AreEqual(ChosenSpeed, SpeedOnDisk(), "Joystick speed in the settings file, after saving worked again");
    }

    private static float SpeedOnDisk() =>
        JsonUtility.FromJson<GameSettings>(File.ReadAllText(Path.Combine(SaveManager.SaveFolder, "gameSettings.json"))).JoystickSpeed;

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
}
