using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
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
        SaveManager.readFile = File.ReadAllText;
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
            return JsonUtility.FromJson<Progress>(File.ReadAllText(file))?.gameStats.TotalCoins ?? 0;
        }
        catch (ArgumentException)
        {
            return 0; // not JSON
        }
    }

    [Test]
    public void SaveThatCouldNotBeReadAtStartup_KeepsItsCoinsOnDiskAfterTheNextGameOver()
    {
        string path = Path.Combine(dir, "progress.json");
        File.WriteAllText(path, JsonUtility.ToJson(new Progress { gameStats = { TotalCoins = 500 } }));
        // Which messages are logged is not what this test checks
        LogAssert.ignoreFailingMessages = true;

        using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.Throws<IOException>(() => File.ReadAllText(path), "Setup: the file must be unreadable");
            // As in GameManager.Awake
            LoadProgress();
        }
        Assert.AreEqual(500f, CoinsIn(path), "Setup: the good save is still there after the failed load");

        // The file is free again; the player finishes a game
        SetPrivate(typeof(GameManager), "State", gameManager, GameState.Playing);
        gameManager.currentPlayStats = new CurrentPlayStats { Score = 10, Coins = 7, EnemiesKilled = 3 };
        gameManager.GameOver();

        float mostCoins = Directory.GetFiles(dir).Max(CoinsIn);
        Assert.GreaterOrEqual(mostCoins, 500f, "The 500 saved coins are in no file of the save folder");
    }

    private const string ProgressFile = "progress.json";
    private const string SettingsFile = "gameSettings.json";

    private string PathOf(string fileName) => Path.Combine(dir, fileName);
    private string TextOf(string fileName) => File.ReadAllText(PathOf(fileName));

    private T Saved<T>(string fileName) => JsonUtility.FromJson<T>(TextOf(fileName));

    // Progress and settings that differ from the defaults
    private void WriteGoodSaves()
    {
        var upgrades = new PlayerStats();
        upgrades.UpgradeStat("Strength", 2);
        File.WriteAllText(PathOf(ProgressFile), JsonUtility.ToJson(new Progress { gameStats = { TotalCoins = 500, RecordScore = 90 }, playerStats = upgrades }));
        File.WriteAllText(PathOf(SettingsFile), JsonUtility.ToJson(new GameSettings { JoystickSpeed = 12 }));
    }

    // As in GameManager.Awake, while the named files (in its load order) cannot be read
    private void LoadAll(Type error, params string[] unreadable)
    {
        SaveManager.readFile = path => unreadable.Contains(Path.GetFileName(path))
            ? throw (Exception)Activator.CreateInstance(error, "read refused")
            : File.ReadAllText(path);
        foreach (string fileName in unreadable)
            LogAssert.Expect(LogType.Error, new Regex($"SaveManager.*{Regex.Escape(fileName)}.*read refused.*not saved in this session"));

        gameManager.gameSettings = SaveManager.Instance.LoadGameSettings();
        LoadProgress();

        SaveManager.readFile = File.ReadAllText;
    }

    private void LoadProgress()
    {
        Progress progress = SaveManager.Instance.LoadProgress();
        gameManager.gameStats = progress.gameStats;
        gameManager.playerStats = progress.playerStats;
    }

    private void SaveAll()
    {
        gameManager.UpdateGameSettings();
        gameManager.SaveProgress();
    }

    private void PlayAGame(int coins)
    {
        SetPrivate(typeof(GameManager), "State", gameManager, GameState.Playing);
        gameManager.currentPlayStats = new CurrentPlayStats { Score = 10, Coins = coins, EnemiesKilled = 3 };
        gameManager.GameOver();
    }

    private T AddChild<T>(Transform parent, string name) where T : Component
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent);
        return child.AddComponent<T>();
    }

    private static void SetField(object target, string name, object value)
    {
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
    }

    // What a press on an Upgrade button does; UpgradesMenuTests covers the button itself
    private void BuyAnUpgrade()
    {
        UpgradesMenu menu = AddChild<UpgradesMenu>(managers.transform, "UpgradesMenu");
        SetField(menu, "_coinsAmount", AddChild<TextMeshProUGUI>(menu.transform, "Coins"));
        SetField(menu, "_upgradePrice", 1f);
        SetField(menu, "_upgradeValue", 1f);
        typeof(UpgradesMenu).GetMethod("TryUpgrade", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(menu, new object[] { "Strength" });
    }

    private void ResetStats()
    {
        StatsMenu menu = AddChild<StatsMenu>(managers.transform, "StatsMenu");
        foreach (string label in new[] { "gamesPlayed", "recordScore", "totalCoins", "spentCoins", "enemiesKilled" })
            SetField(menu, label, AddChild<TextMeshProUGUI>(menu.transform, label));
        menu.ResetGameStats();
    }

    [Test]
    public void FailedRead_LoadsDefaultsLogsOneErrorAndLaterSavesLeaveTheFile(
        [Values(ProgressFile, SettingsFile)] string fileName,
        [Values(typeof(IOException), typeof(UnauthorizedAccessException))] Type error)
    {
        WriteGoodSaves();
        string old = TextOf(fileName);

        LoadAll(error, fileName);
        SaveAll();
        SaveAll();

        object loaded = fileName == SettingsFile ? gameManager.gameSettings
            : new Progress { gameStats = gameManager.gameStats, playerStats = gameManager.playerStats };
        Assert.AreEqual(JsonUtility.ToJson(Activator.CreateInstance(loaded.GetType())), JsonUtility.ToJson(loaded));
        Assert.AreEqual(old, TextOf(fileName));
        Assert.IsFalse(File.Exists(PathOf(fileName) + ".corrupt"), "A file that was not read is not known to be damaged");
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void FailedReadOfTheProgress_GameOverAndPurchaseLeaveTheFile()
    {
        WriteGoodSaves();
        string old = TextOf(ProgressFile);
        LoadAll(typeof(IOException), ProgressFile);

        PlayAGame(7);
        BuyAnUpgrade();

        Assert.AreEqual(1f, gameManager.gameStats.SpentCoins, "Setup: the purchase went through");
        Assert.AreEqual(old, TextOf(ProgressFile));
        LoadAll(typeof(IOException)); // the next launch
        Assert.AreEqual(500f, gameManager.gameStats.TotalCoins);
        Assert.AreEqual(3f, gameManager.playerStats.GetStatValue("Strength"));
    }

    [Test]
    public void StatsResetAfterAFailedRead_WritesDefaultsAndLaterSavesWork()
    {
        WriteGoodSaves();
        LoadAll(typeof(IOException), ProgressFile);

        ResetStats();

        Assert.AreEqual(JsonUtility.ToJson(new Progress()), TextOf(ProgressFile));
        PlayAGame(7);
        BuyAnUpgrade();
        Progress saved = Saved<Progress>(ProgressFile);
        Assert.AreEqual(6f, saved.gameStats.TotalCoins);
        Assert.AreEqual(2f, saved.playerStats.GetStatValue("Strength"));
    }

    [Test]
    public void SettingsResetAfterAFailedRead_WritesDefaultsAndLaterSavesWork()
    {
        WriteGoodSaves();
        LoadAll(typeof(IOException), SettingsFile, ProgressFile);
        string oldProgress = TextOf(ProgressFile);

        gameManager.ResetGameSettings();

        Assert.AreEqual(JsonUtility.ToJson(new GameSettings()), TextOf(SettingsFile));
        gameManager.gameSettings.JoystickSpeed = 14;
        SaveAll();
        Assert.AreEqual(14f, Saved<GameSettings>(SettingsFile).JoystickSpeed);
        Assert.AreEqual(oldProgress, TextOf(ProgressFile), "A settings reset does not give up the progress");
    }

    [Test]
    public void SavesWorkAgain_OnceTheFilesLoad()
    {
        WriteGoodSaves();
        LoadAll(typeof(IOException), SettingsFile, ProgressFile);
        LoadAll(typeof(IOException), ProgressFile);
        string oldProgress = TextOf(ProgressFile);

        gameManager.playerStats.UpgradeStat("Strength", 1);
        gameManager.gameSettings.JoystickSpeed = 14;
        SaveAll();
        Assert.AreEqual(oldProgress, TextOf(ProgressFile), "The progress is still unread");
        Assert.AreEqual(14f, Saved<GameSettings>(SettingsFile).JoystickSpeed);

        LoadAll(typeof(IOException));
        gameManager.gameStats.TotalCoins = 501;
        gameManager.playerStats.UpgradeStat("Strength", 1);
        SaveAll();
        Progress saved = Saved<Progress>(ProgressFile);
        Assert.AreEqual(501f, saved.gameStats.TotalCoins);
        Assert.AreEqual(4f, saved.playerStats.GetStatValue("Strength"));
    }

    [TestCase("")]
    [TestCase("{ not json")]
    public void DamagedFile_IsCopiedAsideResetAndSavedAgain(string damaged)
    {
        File.WriteAllText(PathOf(ProgressFile), damaged);
        LogAssert.Expect(LogType.Warning, new Regex(@"progress\.json.*Copied it to 'progress\.json\.corrupt'"));

        LoadAll(typeof(IOException));

        Assert.AreEqual(damaged, TextOf(ProgressFile + ".corrupt"));
        Assert.AreEqual(JsonUtility.ToJson(new Progress()), TextOf(ProgressFile));
        PlayAGame(7);
        Assert.AreEqual(7f, CoinsIn(PathOf(ProgressFile)));
    }

    [TestCase(typeof(IOException))]
    [TestCase(typeof(UnauthorizedAccessException))]
    public void DamagedFileThatCannotBeCopied_LoadsDefaultsAndDoesNotClaimACopy(Type error)
    {
        File.WriteAllText(PathOf(ProgressFile), "{ not json");
        string copy = PathOf(ProgressFile) + ".corrupt";
        File.WriteAllText(copy, "older copy");
        LogAssert.Expect(LogType.Warning, new Regex(@"^(?!.*[Cc]opied).*progress\.json.*$", RegexOptions.Singleline));

        // An open handle refuses the copy with IOException, a read-only file with UnauthorizedAccessException
        FileStream handle = error == typeof(IOException) ? new FileStream(copy, FileMode.Open, FileAccess.Read, FileShare.None) : null;
        if (handle == null)
            File.SetAttributes(copy, FileAttributes.ReadOnly);
        try
        {
            Assert.Throws(error, () => File.Copy(PathOf(ProgressFile), copy, true), "Setup: the copy must fail");
            Assert.DoesNotThrow(() => LoadAll(typeof(IOException)));
        }
        finally
        {
            handle?.Dispose();
            File.SetAttributes(copy, FileAttributes.Normal);
        }

        Assert.AreEqual(JsonUtility.ToJson(new GameStats()), JsonUtility.ToJson(gameManager.gameStats));
        LogAssert.NoUnexpectedReceived();
    }
}
