// The test reads the key bindings from the Project Settings, so it exists only in the Editor
#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;

// One press of Space is one shot, also after a click on the Shoot button.
// A test cannot press a key with the old Input Manager, so PlayerController does not see this Space:
// it only reaches the UI, and every shot it fires there comes on top of PlayerController's own shot.
[Category("menus")][Category("player")]
public class SpaceAfterShootButtonTests : PlaySceneTest
{
    [UnityTest]
    public IEnumerator Space_AfterAClickOnTheShootButton_FiresNoSecondShotThroughTheButton()
    {
        CreateManagers();
        yield return StartGame();
        Object.FindFirstObjectByType<SpawnManager>().CancelInvoke();

        EventSystem eventSystem = EventSystem.current;
        SpaceKeyInput keyboard = eventSystem.gameObject.AddComponent<SpaceKeyInput>();
        eventSystem.GetComponent<BaseInputModule>().inputOverride = keyboard;
        // The UI ignores input while the Editor window is in the background
        eventSystem.SendMessage("OnApplicationFocus", true);
        yield return null;

        int shotsBefore = CountShots();
        Click(GameObject.Find("Shoot Button"));
        yield return null;
        Assert.AreEqual(shotsBefore + 1, CountShots(), "Shots after the click on the button");

        keyboard.SpaceDown = true;
        yield return null;
        keyboard.SpaceDown = false;
        yield return null;

        Assert.AreEqual(shotsBefore + 1, CountShots(),
            "Space also pressed the Shoot button: a second shot beside the one of PlayerController");
    }

    private static int CountShots() => Object.FindObjectsByType<ShotController>(FindObjectsSortMode.None).Length;

    // The events that the input module sends for a mouse click
    private static void Click(GameObject button)
    {
        PointerEventData click = new PointerEventData(EventSystem.current);
        ExecuteEvents.Execute(button, click, ExecuteEvents.pointerDownHandler);
        ExecuteEvents.Execute(button, click, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.Execute(button, click, ExecuteEvents.pointerClickHandler);
    }

    // A keyboard on which only Space can be pressed. It presses the axes that Space is bound to in the project.
    private class SpaceKeyInput : BaseInput
    {
        public bool SpaceDown;
        private readonly HashSet<string> spaceAxes = new();

        protected override void Awake()
        {
            Object inputManager = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/InputManager.asset")[0];
            foreach (SerializedProperty axis in new SerializedObject(inputManager).FindProperty("m_Axes"))
            {
                if (axis.FindPropertyRelative("positiveButton").stringValue == "space"
                    || axis.FindPropertyRelative("altPositiveButton").stringValue == "space")
                    spaceAxes.Add(axis.FindPropertyRelative("m_Name").stringValue);
            }
        }

        public override bool GetButtonDown(string buttonName) => SpaceDown && spaceAxes.Contains(buttonName);
        public override float GetAxisRaw(string axisName) => 0f;
        public override bool mousePresent => false;
        public override int touchCount => 0;
    }
}
#endif
