using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

// The player presses a Settings slider and the app goes to the background before the finger moves (#138).
// The touch goes through Unity's own input module, in the real MainMenu.
[Category("settings")][Category("saves")]
public class SettingsPressFocusLossTests : PlaySceneTest
{
    public enum Row { JoystickSpeed, SpawnInterval, WorldScale }

    private int saves;
    private Slider slider;
    private TMP_Text label;
    private OneFinger finger;

    [UnityTest]
    public IEnumerator LeavingTheAppDuringAPress_KeepsTheValueTheLabelShows()
    {
        yield return OpenSettings(Row.JoystickSpeed);
        yield return Press(TrackPosition(1));
        Assert.AreEqual("20", label.text, "The press did not move the slider");

        LeaveApp();

        // The app can be closed from here, and then the next start reads this file
        Assert.AreEqual(20f, SavedSettings().JoystickSpeed, 1e-5f, "Joystick speed in the settings file after leaving the app");
    }

    [UnityTest]
    public IEnumerator LeavingTheAppDuringAPress_KeepsTheSpawnInterval()
    {
        yield return OpenSettings(Row.SpawnInterval);
        yield return Press(TrackPosition(1));
        Assert.AreEqual("5 s", label.text, "The press did not move the slider");

        LeaveApp();

        Assert.AreEqual(5f, SavedSettings().SpawnInterval, 1e-5f, "Spawn interval in the settings file after leaving the app");
    }

    [UnityTest]
    public IEnumerator LeavingTheAppDuringAPress_KeepsTheWorldScale()
    {
        yield return OpenSettings(Row.WorldScale);
        yield return Press(TrackPosition(1));
        Assert.AreEqual("3", label.text, "The press did not move the slider");

        LeaveApp();

        Assert.AreEqual(3f, SavedSettings().WorldScale, 1e-5f, "World scale in the settings file after leaving the app");
    }

    // The app can lose the focus and keep running, so no pause follows
    [UnityTest]
    public IEnumerator LosingOnlyTheFocusDuringAPress_KeepsTheValueTheLabelShows([Values] Row row)
    {
        yield return OpenSettings(row);
        yield return Press(TrackPosition(1));
        (string shown, float expected) = row switch
        {
            Row.JoystickSpeed => ("20", 20f),
            Row.SpawnInterval => ("5 s", 5f),
            _ => ("3", 3f)
        };
        Assert.AreEqual(shown, label.text, "The press did not move the slider");

        SendToAll("OnApplicationFocus", false);

        GameSettings saved = SavedSettings();
        float actual = row switch
        {
            Row.JoystickSpeed => saved.JoystickSpeed,
            Row.SpawnInterval => saved.SpawnInterval,
            _ => saved.WorldScale
        };
        Assert.AreEqual(expected, actual, 1e-5f, row + " in the settings file after the focus loss");
        Assert.AreEqual(1, saves, "Saves after the focus loss");
    }

    [UnityTest]
    public IEnumerator KeyStepAfterOnlyTheFocusWasLost_WithNoRelease_WritesOnce([Values] Row row)
    {
        yield return OpenSettings(row);
        yield return Press(HandlePosition());
        SendToAll("OnApplicationFocus", false);
        SendToAll("OnApplicationFocus", true);
        Assert.AreEqual(0, saves, "Saves before the key step");

        StepRight();

        Assert.AreEqual(1, saves, "Saves after the key step");
    }

    // A pause can come with no focus loss before it
    [UnityTest]
    public IEnumerator PausingTheAppDuringAPress_WritesOnce()
    {
        yield return OpenSettings(Row.JoystickSpeed);
        yield return Press(TrackPosition(1));

        SendToAll("OnApplicationPause", true);

        Assert.AreEqual(1, saves, "Saves after the pause");
        Assert.AreEqual(20f, SavedSettings().JoystickSpeed, 1e-5f, "Joystick speed in the settings file");
    }

    [UnityTest]
    public IEnumerator KeyStepAfterTheReturn_WithNoRelease_WritesOnce([Values] Row row)
    {
        yield return OpenSettings(row);
        yield return Press(HandlePosition());
        LeaveApp();
        ReturnToApp();

        StepRight();

        Assert.AreEqual(1, saves, "Saves after the key step");
    }

    [UnityTest]
    public IEnumerator LeavingTheAppDuringAPressOnTheHandle_WritesNothing([Values] Row row)
    {
        yield return OpenSettings(row);
        string startValue = label.text;
        yield return Press(HandlePosition());
        Assert.AreEqual(startValue, label.text, "The press moved the slider");

        LeaveApp();

        Assert.AreEqual(0, saves);
    }

    [UnityTest]
    public IEnumerator DragThatGoesOnAfterTheReturn_WritesOnceOnRelease()
    {
        yield return OpenSettings(Row.JoystickSpeed);
        yield return Press(TrackPosition(1));
        LeaveApp();
        ReturnToApp();
        saves = 0;

        finger.Touch(TouchPhase.Moved, TrackPosition(0));
        yield return null;
        Assert.AreEqual("5", label.text, "The drag did not move the slider");
        Assert.AreEqual(0, saves, "Saves during the drag");
        finger.Touch(TouchPhase.Ended, TrackPosition(0));
        yield return null;

        Assert.AreEqual(1, saves, "Saves after the release");
    }

    // Unity's input module may also release a drag after the focus loss, and that must not write again
    [UnityTest]
    public IEnumerator LeavingTheAppDuringADrag_KeepsTheValue_AndWritesOnce()
    {
        yield return OpenSettings(Row.JoystickSpeed);
        yield return Press(HandlePosition());
        finger.Touch(TouchPhase.Moved, TrackPosition(1));
        yield return null;
        Assert.AreEqual("20", label.text, "The drag did not move the slider");
        Assert.AreEqual(0, saves, "Saves during the drag");

        LeaveApp();

        Assert.AreEqual(20f, SavedSettings().JoystickSpeed, 1e-5f, "Joystick speed in the settings file after leaving the app");
        yield return null;
        Assert.AreEqual(1, saves, "Saves after leaving the app");
    }

    [UnityTest]
    public IEnumerator ReleaseAfterTheReturn_WritesNothingMore()
    {
        yield return OpenSettings(Row.JoystickSpeed);
        yield return Press(TrackPosition(1));
        LeaveApp();
        ReturnToApp();
        Assert.AreEqual(1, saves, "Saves after the return");

        finger.Touch(TouchPhase.Ended, TrackPosition(1));
        yield return null;

        Assert.AreEqual(1, saves, "Saves after the release");
    }

    // A focus loss can come after a test ended with Settings open, for example when Play Mode ends (#153)
    [UnityTest]
    public IEnumerator LeavingTheAppAfterATestEndedDuringAPress_ChangesNoRealSave()
    {
        yield return OpenSettings(Row.JoystickSpeed);
        yield return Press(TrackPosition(1));
        Assert.AreEqual("20", label.text, "The press did not move the slider");

        yield return EndTestThenLeaveApp();
    }

    // The teardown also runs after a failed test, which can stop at any frame of the press
    [UnityTest]
    public IEnumerator LeavingTheAppAfterATestStoppedInTheFirstFrameOfAPress_ChangesNoRealSave()
    {
        yield return OpenSettings(Row.JoystickSpeed);
        finger.Touch(TouchPhase.Began, TrackPosition(1));
        yield return null;
        Assert.AreEqual("20", label.text, "The press did not move the slider");

        yield return EndTestThenLeaveApp();
    }

    // Runs the teardown inside the test, with a folder that stands in for the real saves
    private IEnumerator EndTestThenLeaveApp()
    {
        const string PlayerSettings = "the player's settings";
        string realSaves = Path.Combine(Path.GetTempPath(), "RealSaves_" + Guid.NewGuid().ToString("N"));
        string settingsFile = Path.Combine(realSaves, "gameSettings.json");
        Directory.CreateDirectory(realSaves);
        File.WriteAllText(settingsFile, PlayerSettings);
        folderAfterTest = realSaves;

        yield return LeaveGameScenes();
        Assert.AreEqual(realSaves, SaveManager.SaveFolder, "The teardown did not go back to the real saves");
        SendToAll("OnApplicationFocus", false);
        SendToAll("OnApplicationPause", true);

        string[] files = Directory.GetFiles(realSaves);
        string settings = File.ReadAllText(settingsFile);
        Directory.Delete(realSaves, true);
        // The teardown runs again after this test, and it needs a temp folder of its own
        UseTempSaves();
        Assert.AreEqual(PlayerSettings, settings, "The real settings file after leaving the app");
        CollectionAssert.AreEqual(new[] { settingsFile }, files, "Files in the real save folder");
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
        UnityEngine.Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
        yield return null;
        yield return null;

        (string name, string labelName) = row switch
        {
            Row.JoystickSpeed => ("Joystick Speed", "Value Text"),
            Row.SpawnInterval => ("Spawn Interval", "Value Name"),
            _ => ("World Scale", "Value Text")
        };
        Transform field = GameObject.Find("Settings Menu").transform.Find("Fields/" + name);
        slider = field.Find("Slider").GetComponent<Slider>();
        label = field.Find(labelName).GetComponent<TMP_Text>();

        finger = EventSystem.current.gameObject.AddComponent<OneFinger>();
        EventSystem.current.GetComponent<StandaloneInputModule>().inputOverride = finger;
        // The Editor may be in the background while the test runs
        SendToAll("OnApplicationFocus", true);
    }

    private IEnumerator Press(Vector2 position)
    {
        finger.Touch(TouchPhase.Began, position);
        yield return null;
        finger.Touch(TouchPhase.Stationary, position);
        yield return null;
        Assert.AreEqual(slider.gameObject, EventSystem.current.currentSelectedGameObject, "The slider did not get the press");
        Assert.AreEqual(0, saves, "Saves during the press");
    }

    private void StepRight() =>
        ExecuteEvents.Execute(slider.gameObject, new AxisEventData(EventSystem.current) { moveDir = MoveDirection.Right }, ExecuteEvents.moveHandler);

    // What Unity sends when the app goes to the background
    private static void LeaveApp()
    {
        SendToAll("OnApplicationFocus", false);
        SendToAll("OnApplicationPause", true);
        Assert.IsFalse(EventSystem.current.isFocused, "The event system did not see the focus loss");
    }

    private static void ReturnToApp()
    {
        SendToAll("OnApplicationPause", false);
        SendToAll("OnApplicationFocus", true);
    }

    private static GameSettings SavedSettings() =>
        JsonUtility.FromJson<GameSettings>(File.ReadAllText(Path.Combine(SaveManager.SaveFolder, "gameSettings.json")));

    private Vector2 HandlePosition() => ScreenPosition(slider.handleRect, 0.5f);

    private Vector2 TrackPosition(float along) => ScreenPosition((RectTransform)slider.handleRect.parent, along);

    private static Vector2 ScreenPosition(RectTransform area, float along)
    {
        Rect rect = area.rect;
        // The menu canvas is an overlay, so it has no camera
        return RectTransformUtility.WorldToScreenPoint(null,
            area.TransformPoint(new Vector2(Mathf.Lerp(rect.xMin, rect.xMax, along), rect.center.y)));
    }

    // Unity sends the application messages to every active object
    private static void SendToAll(string message, bool value)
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

    // The only input is one finger; the real mouse and keys do not disturb the test
    private class OneFinger : BaseInput
    {
        private Touch touch;
        private int count;

        public void Touch(TouchPhase phase, Vector2 position)
        {
            touch = new Touch { fingerId = 0, position = position, phase = phase, type = TouchType.Direct };
            count = 1;
        }

        public override int touchCount => count;
        public override Touch GetTouch(int index) => touch;
        public override bool touchSupported => true;
        public override bool mousePresent => false;
        public override Vector2 mousePosition => Vector2.zero;
        public override Vector2 mouseScrollDelta => Vector2.zero;
        public override bool GetMouseButton(int button) => false;
        public override bool GetMouseButtonDown(int button) => false;
        public override bool GetMouseButtonUp(int button) => false;
        public override float GetAxisRaw(string axisName) => 0;
        public override bool GetButtonDown(string buttonName) => false;
    }
}
