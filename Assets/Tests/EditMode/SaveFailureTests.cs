using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// A save that cannot be written must never interrupt the game (#26).
// A folder named "<file>.tmp" blocks the temp-file write, as on a device that refuses the write.
[Category("saves")][Category("flow")]
public class SaveFailureTests
{
    private string dir;
    private GameObject managers;
    private GameManager gameManager;
    private float timeScale;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "SaveFailureTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        SaveManager.SaveFolder = dir;
        timeScale = Time.timeScale;

        // EditMode runs no Awake, so wire the singletons by hand; GameManager.Awake would load real saves.
        managers = new GameObject("Managers");
        EventManager.Instance = managers.AddComponent<EventManager>();
        SetPrivate(typeof(SaveManager), "Instance", null, managers.AddComponent<SaveManager>());
        gameManager = managers.AddComponent<GameManager>();
        GameManager.Instance = gameManager;
        gameManager.gameStats = new GameStats();
        gameManager.currentPlayStats = new CurrentPlayStats { Score = 10, Coins = 7, EnemiesKilled = 3 };
    }

    [TearDown]
    public void TearDown()
    {
        GameManager.Instance = null;
        EventManager.Instance = null;
        SetPrivate(typeof(SaveManager), "Instance", null, null);
        UnityEngine.Object.DestroyImmediate(managers);
        Time.timeScale = timeScale;
        SaveManager.SaveFolder = null;
        Directory.Delete(dir, true);
    }

    // State and SaveManager.Instance have private setters; the tests need a running game without loading PlayScene.
    private static void SetPrivate(Type type, string property, object target, object value)
    {
        type.GetProperty(property).SetValue(target, value);
    }

    private string BlockWrite(string fileName)
    {
        string path = Path.Combine(dir, fileName);
        Directory.CreateDirectory(path + ".tmp");
        return path;
    }

    private void UnblockWrite(string path)
    {
        Directory.Delete(path + ".tmp");
    }

    private static Regex SaveError(string fileName) => new Regex("SaveManager.*" + Regex.Escape(fileName));

    [TestCase(GameState.Playing)]
    [TestCase(GameState.Paused)]
    public void GameOver_WhenStatsSaveFails_EndsTheGameAndCountsItOnce(GameState from)
    {
        SetPrivate(typeof(GameManager), "State", gameManager, from);
        BlockWrite("progress.json");
        LogAssert.Expect(LogType.Error, SaveError("progress.json"));

        gameManager.GameOver();
        gameManager.GameOver();

        Assert.AreEqual(GameState.GameOver, gameManager.State);
        Assert.AreEqual(0f, Time.timeScale);
        Assert.AreEqual(1, gameManager.gameStats.GamesPlayed);
        Assert.AreEqual(7f, gameManager.gameStats.TotalCoins);
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void SaveFile_WhenTempFileCannotBeWritten_LogsOneErrorAndKeepsTheOldSave()
    {
        string path = BlockWrite("progress.json");
        string old = JsonUtility.ToJson(new Progress { gameStats = { GamesPlayed = 4 } });
        File.WriteAllText(path, old);
        LogAssert.Expect(LogType.Error, new Regex(@"SaveManager.*progress\.json.*\(.+\)"));

        Assert.DoesNotThrow(() => SaveManager.SaveFile(new Progress { gameStats = { GamesPlayed = 5 } }, path));

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(old, File.ReadAllText(path));
    }

    [Test]
    public void FailedStatsSave_IsWrittenByTheNextSuccessfulSave()
    {
        SetPrivate(typeof(GameManager), "State", gameManager, GameState.Playing);
        string path = BlockWrite("progress.json");
        LogAssert.Expect(LogType.Error, SaveError("progress.json"));
        gameManager.GameOver();
        UnblockWrite(path);

        gameManager.SaveProgress();

        GameStats saved = JsonUtility.FromJson<Progress>(File.ReadAllText(path)).gameStats;
        Assert.AreEqual(1, saved.GamesPlayed);
        Assert.AreEqual(7f, saved.TotalCoins);
        Assert.AreEqual(10, saved.RecordScore);
    }

    [Test]
    public void LoadFile_MissingFileAndWriteFails_ReturnsDefaults()
    {
        string path = BlockWrite("gameSettings.json");
        LogAssert.Expect(LogType.Error, SaveError("gameSettings.json"));

        GameSettings loaded = null;
        Assert.DoesNotThrow(() => loaded = SaveManager.LoadFile<GameSettings>(path));

        Assert.IsNotNull(loaded);
        Assert.AreEqual(new GameSettings().SpawnInterval, loaded.SpawnInterval);
    }

    [Test]
    public void LoadFile_RepairedFileAndWriteFails_ReturnsRepairedData()
    {
        var saved = new PlayerStats();
        saved.upgradableStats.Find(s => s.Name == "Strength").Value = 3;
        saved.upgradableStats.RemoveAll(s => s.Name == "Defense");
        string path = BlockWrite("progress.json");
        File.WriteAllText(path, JsonUtility.ToJson(new Progress { playerStats = saved }));
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*Defense"));
        LogAssert.Expect(LogType.Error, SaveError("progress.json"));

        PlayerStats loaded = null;
        Assert.DoesNotThrow(() => loaded = SaveManager.LoadFile<Progress>(path).playerStats);

        Assert.AreEqual(1f, loaded.GetStatValue("Defense"));
        Assert.AreEqual(3f, loaded.GetStatValue("Strength"));
    }
}
