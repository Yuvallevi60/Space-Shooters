using System.Collections;
using System.IO;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

// The player presses a Settings slider and the app goes to the background before the finger moves.
// The touch goes through Unity's own input module, in the real MainMenu.
[Category("settings")][Category("saves")]
public class SettingsPressFocusLossTests : PlaySceneTest
{
    [UnityTest]
    public IEnumerator LeavingTheAppDuringAPress_KeepsTheValueTheLabelShows()
    {
        WriteSave("gameSettings.json", "{\"joystickType\":0,\"JoystickSpeed\":12.0,\"SpawnRate\":2.5,\"WorldScale\":2.0}");
        CreateManagers();
        yield return LoadMainMenu();
        Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
        yield return null;
        yield return null;

        Transform row = GameObject.Find("Settings Menu").transform.Find("Fields/Joystick Speed");
        Slider slider = row.Find("Slider").GetComponent<Slider>();
        TMP_Text label = row.Find("Value Text").GetComponent<TMP_Text>();
        EventSystem eventSystem = EventSystem.current;
        OneFinger finger = eventSystem.gameObject.AddComponent<OneFinger>();
        eventSystem.GetComponent<StandaloneInputModule>().inputOverride = finger;
        // The Editor may be in the background while the test runs
        SendToAll("OnApplicationFocus", true);

        finger.Press(TrackEnd(slider));
        yield return null;
        finger.Hold();
        yield return null;
        Assert.AreEqual("20", label.text, "The press did not move the slider");

        // What Unity sends when the app goes to the background
        SendToAll("OnApplicationFocus", false);
        SendToAll("OnApplicationPause", true);
        Assert.IsFalse(eventSystem.isFocused, "The event system did not see the focus loss");

        // The app can be closed from here, and then the next start reads this file
        Assert.AreEqual(20f, SavedJoystickSpeed(), 1e-5f, "Joystick speed in the settings file after leaving the app");
    }

    private static float SavedJoystickSpeed() =>
        JsonUtility.FromJson<GameSettings>(File.ReadAllText(Path.Combine(SaveManager.SaveFolder, "gameSettings.json"))).JoystickSpeed;

    private static Vector2 TrackEnd(Slider slider)
    {
        RectTransform track = (RectTransform)slider.handleRect.parent;
        // The menu canvas is an overlay, so it has no camera
        return RectTransformUtility.WorldToScreenPoint(null,
            track.TransformPoint(new Vector2(track.rect.xMax, track.rect.center.y)));
    }

    // Unity sends the application messages to every active object
    private static void SendToAll(string message, bool value)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            root.BroadcastMessage(message, value, SendMessageOptions.DontRequireReceiver);
        GameManager.Instance.transform.root.gameObject.BroadcastMessage(message, value, SendMessageOptions.DontRequireReceiver);
    }

    // The only input is one finger; the real mouse and keys do not disturb the test
    private class OneFinger : BaseInput
    {
        private Touch touch;
        private int count;

        public void Press(Vector2 position)
        {
            touch = new Touch { fingerId = 0, position = position, phase = TouchPhase.Began, type = TouchType.Direct };
            count = 1;
        }

        public void Hold() => touch.phase = TouchPhase.Stationary;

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
