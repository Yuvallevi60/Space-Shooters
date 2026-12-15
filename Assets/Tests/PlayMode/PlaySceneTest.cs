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
    private const int PlaySceneIndex = 1;
    private const float LoadTimeout = 10f;

    private string dir;

    [SetUp]
    public void UseTempSaves()
    {
        dir = Path.Combine(Path.GetTempPath(), "PlaySceneTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        SaveManager.SaveFolder = dir;
    }

    [UnityTearDown]
    public IEnumerator LeavePlayScene()
    {
        // Leave PlayScene while the saves still go to the temp folder: a game that ends now
        // would otherwise write its Game Over into the real files.
        Scene playScene = SceneManager.GetSceneByBuildIndex(PlaySceneIndex);
        if (playScene.isLoaded)
        {
            // Unity cannot unload its only scene. PlayScene stays the active one until it is gone,
            // so whatever it spawns meanwhile goes away with it.
            SceneManager.CreateScene("After PlayScene");
            yield return SceneManager.UnloadSceneAsync(playScene);
        }

        // These managers hold the test's saves, so they must not outlive the temp folder
        RemoveManagers();
        Time.timeScale = 1;
        SaveManager.SaveFolder = null;
        Directory.Delete(dir, true);
    }

    protected void WriteSave(string fileName, string json) => File.WriteAllText(Path.Combine(dir, fileName), json);

    // ManagersBootstrap created managers from the real saves before any test code ran.
    // Replace them, so GameManager.Awake loads the saves of the test.
    protected void CreateManagers()
    {
        RemoveManagers();
        GameObject managers = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Managers"));
        UnityEngine.Object.DontDestroyOnLoad(managers);
    }

    // Presses Play and returns once every Start in PlayScene has run
    protected IEnumerator StartGame()
    {
        GameManager.Instance.StartGame();

        float deadline = Time.realtimeSinceStartup + LoadTimeout;
        while (!SceneManager.GetSceneByBuildIndex(PlaySceneIndex).isLoaded)
        {
            Assert.Less(Time.realtimeSinceStartup, deadline, "PlayScene did not load");
            yield return null;
        }
        yield return null;
    }

    private static void RemoveManagers()
    {
        // Immediate, so the new managers do not find the old Instance and destroy themselves
        if (GameManager.Instance != null)
            UnityEngine.Object.DestroyImmediate(GameManager.Instance.transform.root.gameObject);
    }
}
