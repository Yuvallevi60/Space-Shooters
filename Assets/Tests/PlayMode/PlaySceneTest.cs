using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// Base for tests that run a real game in PlayScene on saves in a temp folder.
// A test writes the saves it needs, then calls CreateManagers, then StartGame.
public abstract class PlaySceneTest
{
    private const int MainMenuIndex = 0;
    private const int PlaySceneIndex = 1;
    private const float WaitTimeout = 10f;

    private string dir;

    // Where SaveFolder points after a test: null means the real saves.
    // A test of the teardown sets a folder that stands in for them.
    protected string folderAfterTest;

    [SetUp]
    public void UseTempSaves()
    {
        folderAfterTest = null;
        dir = Path.Combine(Path.GetTempPath(), "PlaySceneTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        SaveManager.SaveFolder = dir;
    }

    [UnityTearDown]
    public IEnumerator LeaveGameScenes()
    {
        // A test that failed right after StartGame or LoadMainMenu leaves a load pending; let it finish first
        yield return null;

        // Leave the game's scenes while the saves still go to the temp folder. Later, a game that ends
        // would write its Game Over into the real files, and an open Settings page its unsaved change.
        yield return Unload(PlaySceneIndex);
        yield return Unload(MainMenuIndex);

        // If one of them is still there, stop here: the saves stay in the temp folder
        AssertNotLoaded(PlaySceneIndex, "PlayScene");
        AssertNotLoaded(MainMenuIndex, "MainMenu");

        // These managers hold the test's saves, so they must not outlive the temp folder
        RemoveManagers();
        Time.timeScale = 1;
        SaveManager.SaveFolder = folderAfterTest;
        Directory.Delete(dir, true);
    }

    private static IEnumerator Unload(int buildIndex)
    {
        Scene scene = SceneManager.GetSceneByBuildIndex(buildIndex);
        if (!scene.isLoaded)
            yield break;

        // Unity cannot unload its only scene. The old scene stays the active one until it is gone,
        // so whatever it spawns meanwhile goes away with it.
        if (SceneManager.sceneCount == 1)
            SceneManager.CreateScene("After the test");
        yield return SceneManager.UnloadSceneAsync(scene);
    }

    private static void AssertNotLoaded(int buildIndex, string sceneName) =>
        Assert.IsFalse(SceneManager.GetSceneByBuildIndex(buildIndex).isLoaded,
            sceneName + " must be unloaded before SaveFolder goes back to the real saves");

    protected void WriteSave(string fileName, string json) => File.WriteAllText(Path.Combine(dir, fileName), json);

    // ManagersBootstrap created managers from the real saves before any test code ran.
    // Replace them, so GameManager.Awake loads the saves of the test.
    protected void CreateManagers()
    {
        RemoveManagers();
        GameObject managers = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Managers"));
        UnityEngine.Object.DontDestroyOnLoad(managers);
    }

    // Returns once every Start in MainMenu has run
    protected static IEnumerator LoadMainMenu()
    {
        SceneManager.LoadScene(MainMenuIndex);
        yield return WaitFor(() => SceneManager.GetSceneByBuildIndex(MainMenuIndex).isLoaded, "MainMenu did not load");
        yield return null;
    }

    // Presses Play and returns once every Start in PlayScene has run
    protected IEnumerator StartGame()
    {
        GameManager.Instance.StartGame();

        yield return WaitFor(() => SceneManager.GetSceneByBuildIndex(PlaySceneIndex).isLoaded, "PlayScene did not load");
        yield return null;
    }

    // Counts real time, so it also works while Game Over or Pause holds Time.timeScale at 0
    protected static IEnumerator WaitFor(Func<bool> condition, string failure)
    {
        float deadline = Time.realtimeSinceStartup + WaitTimeout;
        while (!condition())
        {
            Assert.Less(Time.realtimeSinceStartup, deadline, failure);
            yield return null;
        }
    }

    private static void RemoveManagers()
    {
        // Immediate, so the new managers do not find the old Instance and destroy themselves
        if (GameManager.Instance != null)
            UnityEngine.Object.DestroyImmediate(GameManager.Instance.transform.root.gameObject);
    }
}
