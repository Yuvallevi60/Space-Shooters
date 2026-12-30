using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// A save that cannot be read at startup is not proven bad: the progress in it must survive the next save.
// Another open handle on the file makes the read fail, as a backup or antivirus tool does.
[Category("saves")]
public class UnreadableSaveTests
{
    private string dir;
    private GameObject managers;
    private GameManager gameManager;
    private float timeScale;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "UnreadableSaveTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        SaveManager.SaveFolder = dir;
        timeScale = Time.timeScale;

        // EditMode runs no Awake, so wire the singletons by hand
        managers = new GameObject("Managers");
        EventManager.Instance = managers.AddComponent<EventManager>();
        SetPrivate(typeof(SaveManager), "Instance", null, managers.AddComponent<SaveManager>());
        gameManager = managers.AddComponent<GameManager>();
        GameManager.Instance = gameManager;
    }

    [TearDown]
    public void TearDown()
    {
        LogAssert.ignoreFailingMessages = false;
        GameManager.Instance = null;
        EventManager.Instance = null;
        SetPrivate(typeof(SaveManager), "Instance", null, null);
        UnityEngine.Object.DestroyImmediate(managers);
        Time.timeScale = timeScale;
        SaveManager.SaveFolder = null;
        Directory.Delete(dir, true);
    }

    private static void SetPrivate(Type type, string property, object target, object value)
    {
        type.GetProperty(property).SetValue(target, value);
    }

    private static float CoinsIn(string file)
    {
        try
        {
            return JsonUtility.FromJson<GameStats>(File.ReadAllText(file))?.TotalCoins ?? 0;
        }
        catch (ArgumentException)
        {
            return 0; // not JSON
        }
    }

    [Test]
    public void SaveThatCouldNotBeReadAtStartup_KeepsItsCoinsOnDiskAfterTheNextGameOver()
    {
        string path = Path.Combine(dir, "gameStats.json");
        File.WriteAllText(path, JsonUtility.ToJson(new GameStats { TotalCoins = 500 }));
        // Which messages are logged is not what this test checks
        LogAssert.ignoreFailingMessages = true;

        using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.Throws<IOException>(() => File.ReadAllText(path), "Setup: the file must be unreadable");
            // As in GameManager.Awake
            gameManager.gameStats = SaveManager.Instance.LoadGameStats();
        }
        Assert.AreEqual(500f, CoinsIn(path), "Setup: the good save is still there after the failed load");

        // The file is free again; the player finishes a game
        SetPrivate(typeof(GameManager), "State", gameManager, GameState.Playing);
        gameManager.currentPlayStats = new CurrentPlayStats { Score = 10, Coins = 7, EnemiesKilled = 3 };
        gameManager.GameOver();

        float mostCoins = Directory.GetFiles(dir).Max(CoinsIn);
        Assert.GreaterOrEqual(mostCoins, 500f, "The 500 saved coins are in no file of the save folder");
    }
}
