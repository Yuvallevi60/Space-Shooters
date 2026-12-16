using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

// What the Android Back button (Escape) does on each screen (#70).
// A test cannot press a key with the old Input Manager, so it calls HandleEscape.
public class BackButtonTests : PlaySceneTest
{
    private const int MainMenuIndex = 0;

    private int quits;

    [UnityTest]
    public IEnumerator Back_OnStats_ShowsTheMainMenuAndDoesNotQuit()
    {
        yield return OpenMainMenu();
        AssertBackClosesPage(MenuHandler.MenuState.Stats, "Stats Menu");
    }

    [UnityTest]
    public IEnumerator Back_OnSettings_ShowsTheMainMenuAndDoesNotQuit()
    {
        yield return OpenMainMenu();
        AssertBackClosesPage(MenuHandler.MenuState.Settings, "Settings Menu");
    }

    [UnityTest]
    public IEnumerator Back_OnUpgrades_ShowsTheMainMenuAndDoesNotQuit()
    {
        yield return OpenMainMenu();
        AssertBackClosesPage(MenuHandler.MenuState.Upgrades, "Upgrades Menu");
    }

    [UnityTest]
    public IEnumerator Back_OnTheMainMenu_QuitsOnce()
    {
        yield return OpenMainMenu();

        GameManager.Instance.HandleEscape();

        Assert.AreEqual(1, quits);
    }

    [UnityTest]
    public IEnumerator Back_OnTheMainMenuAfterBackFromAPage_QuitsOnce()
    {
        yield return OpenMainMenu();
        ShowPage(MenuHandler.MenuState.Stats);

        GameManager.Instance.HandleEscape();
        Assert.AreEqual(0, quits, "Quits after the Back that closes the page");

        GameManager.Instance.HandleEscape();
        Assert.AreEqual(1, quits, "Quits after the Back on the main menu");
    }

    [UnityTest]
    public IEnumerator Back_WithTheJoystickTypeListOpen_LeavesNoListAndTheMainMenuResponds()
    {
        yield return OpenMainMenu();
        ShowPage(MenuHandler.MenuState.Settings);
        yield return null;

        ExecuteEvents.Execute(GameObject.Find("Dropdown"), new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
        yield return null;
        // The names Unity gives the open list and the invisible full-screen button behind it
        Assert.IsNotNull(GameObject.Find("Dropdown List"), "The list did not open");
        Assert.IsNotNull(GameObject.Find("Blocker"), "The list has no blocker");

        GameManager.Instance.HandleEscape();
        yield return null;

        Assert.IsNull(GameObject.Find("Dropdown List"), "The list is still on screen");
        Assert.IsNull(GameObject.Find("Blocker"), "The blocker still covers the main menu");
        Button[] buttons = FindActive("Main Menu").GetComponentsInChildren<Button>();
        Assert.AreEqual(4, buttons.Length, "Stats, Upgrades, Play and Settings");
        foreach (Button button in buttons)
            AssertGetsClicks(button);
    }

    [UnityTest]
    public IEnumerator Back_InAGame_PausesThenResumesAndIsIgnoredOnGameOver()
    {
        CreateManagers();
        CountQuits();
        yield return StartGame();

        GameManager.Instance.HandleEscape();
        Assert.AreEqual(GameState.Paused, GameManager.Instance.State);

        GameManager.Instance.HandleEscape();
        Assert.AreEqual(GameState.Playing, GameManager.Instance.State);

        GameManager.Instance.GameOver();
        GameManager.Instance.HandleEscape();
        Assert.AreEqual(GameState.GameOver, GameManager.Instance.State);
        Assert.AreEqual(0, quits);
    }

    private IEnumerator OpenMainMenu()
    {
        CreateManagers();
        CountQuits();
        SceneManager.LoadScene(MainMenuIndex);
        yield return WaitFor(() => SceneManager.GetSceneByBuildIndex(MainMenuIndex).isLoaded, "MainMenu did not load");
        // Every Start in the scene has run after this
        yield return null;
    }

    private void CountQuits()
    {
        quits = 0;
        GameManager.Instance.quitGame = () => quits++;
    }

    private static void ShowPage(MenuHandler.MenuState page)
    {
        Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)page);
    }

    private void AssertBackClosesPage(MenuHandler.MenuState page, string pageName)
    {
        ShowPage(page);
        FindActive(pageName);
        Assert.IsNull(GameObject.Find("Main Menu"), "The main menu is open behind the page");

        GameManager.Instance.HandleEscape();

        Assert.AreEqual(0, quits, "Back on an inner page quit the game");
        FindActive("Main Menu");
        Assert.IsNull(GameObject.Find(pageName), $"{pageName} is still open");
    }

    // GameObject.Find sees only active objects
    private static GameObject FindActive(string name)
    {
        GameObject found = GameObject.Find(name);
        Assert.IsNotNull(found, $"{name} is not open");
        return found;
    }

    // A press on the middle of the button reaches it, and nothing lies over it
    private static void AssertGetsClicks(Button button)
    {
        Canvas canvas = button.GetComponentInParent<Canvas>().rootCanvas;
        Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        RectTransform rect = (RectTransform)button.transform;
        PointerEventData press = new PointerEventData(EventSystem.current)
        {
            position = RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(rect.rect.center))
        };

        List<RaycastResult> hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(press, hits);

        Assert.IsNotEmpty(hits, $"Nothing gets a press on {button.name}");
        Assert.AreEqual(button.gameObject, ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject),
            $"{hits[0].gameObject.name} gets the press on {button.name}");
        Assert.IsTrue(button.IsInteractable(), $"{button.name} is disabled");
    }
}
