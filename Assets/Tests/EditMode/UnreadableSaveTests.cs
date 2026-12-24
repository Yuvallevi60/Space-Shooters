using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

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

    private const string StatsFile = "gameStats.json";
    private const string UpgradesFile = "playerStats.json";
    private const string SettingsFile = "gameSettings.json";

    private string PathOf(string fileName) => Path.Combine(dir, fileName);
    private string TextOf(string fileName) => File.ReadAllText(PathOf(fileName));

    // Progress and settings that differ from the defaults
    private void WriteGoodSaves()
    {
        var upgrades = new PlayerStats();
        upgrades.UpgradeStat("Strength", 2);
        File.WriteAllText(PathOf(StatsFile), JsonUtility.ToJson(new GameStats { TotalCoins = 500, RecordScore = 90 }));
        File.WriteAllText(PathOf(UpgradesFile), JsonUtility.ToJson(upgrades));
        File.WriteAllText(PathOf(SettingsFile), JsonUtility.ToJson(new GameSettings { SpawnRate = 2.5f }));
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
        gameManager.gameStats = SaveManager.Instance.LoadGameStats();
        gameManager.playerStats = SaveManager.Instance.LoadPlayerStats();

        SaveManager.readFile = File.ReadAllText;
    }

    private void SaveAll()
    {
        gameManager.UpdateGameSettings();
        SaveManager.Instance.SaveGameStats(gameManager.gameStats);
        gameManager.UpdatePlayerStats();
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
        // Every object already has a Transform, and Unity refuses to add another
        return child.TryGetComponent(out T existing) ? existing : child.AddComponent<T>();
    }

    private static void SetField(object target, string name, object value)
    {
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
    }

    // Presses the first Upgrade button of a menu built like the one in MainMenu.unity
    private void BuyAnUpgrade()
    {
        UpgradesMenu menu = AddChild<UpgradesMenu>(managers.transform, "UpgradesMenu");
        Transform template = AddChild<Transform>(menu.transform, "Template");
        AddChild<TextMeshProUGUI>(template, "Name");
        AddChild<TextMeshProUGUI>(template, "Value");
        AddChild<Slider>(template, "Slider");
        AddChild<Button>(template, "Button");
        Transform container = AddChild<Transform>(menu.transform, "Container");
        SetField(menu, "updateTemplate", template);
        SetField(menu, "updatesContainer", container);
        SetField(menu, "_coinsAmount", AddChild<TextMeshProUGUI>(menu.transform, "Coins"));
        SetField(menu, "_upgradePrice", 1f);
        SetField(menu, "_upgradeValue", 1f);
        typeof(UpgradesMenu).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(menu, null);

        container.GetChild(0).Find("Button").GetComponent<Button>().onClick.Invoke();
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
        [Values(StatsFile, UpgradesFile, SettingsFile)] string fileName,
        [Values(typeof(IOException), typeof(UnauthorizedAccessException))] Type error)
    {
        WriteGoodSaves();
        string old = TextOf(fileName);

        LoadAll(error, fileName);
        SaveAll();
        SaveAll();

        object loaded = fileName == StatsFile ? gameManager.gameStats
            : fileName == UpgradesFile ? gameManager.playerStats
            : (object)gameManager.gameSettings;
        Assert.AreEqual(JsonUtility.ToJson(Activator.CreateInstance(loaded.GetType())), JsonUtility.ToJson(loaded));
        Assert.AreEqual(old, TextOf(fileName));
        Assert.IsFalse(File.Exists(PathOf(fileName) + ".corrupt"), "A file that was not read is not known to be damaged");
        LogAssert.NoUnexpectedReceived();
    }

    [TestCase(StatsFile)]
    [TestCase(UpgradesFile)]
    public void FailedReadOfOneStatsFile_GameOverAndPurchaseChangeNeitherFile(string unreadable)
    {
        WriteGoodSaves();
        string oldStats = TextOf(StatsFile);
        string oldUpgrades = TextOf(UpgradesFile);
        LoadAll(typeof(IOException), unreadable);

        PlayAGame(7);
        BuyAnUpgrade();

        Assert.AreEqual(1f, gameManager.gameStats.SpentCoins, "Setup: the purchase went through");
        Assert.AreEqual(oldStats, TextOf(StatsFile));
        Assert.AreEqual(oldUpgrades, TextOf(UpgradesFile));
        LoadAll(typeof(IOException)); // the next launch
        Assert.AreEqual(500f, gameManager.gameStats.TotalCoins);
        Assert.AreEqual(3f, gameManager.playerStats.GetStatValue("Strength"));
    }

    [TestCase(StatsFile)]
    [TestCase(UpgradesFile)]
    public void StatsResetAfterAFailedRead_WritesBothDefaultsAndLaterSavesWork(string unreadable)
    {
        WriteGoodSaves();
        LoadAll(typeof(IOException), unreadable);

        ResetStats();

        Assert.AreEqual(JsonUtility.ToJson(new GameStats()), TextOf(StatsFile));
        Assert.AreEqual(JsonUtility.ToJson(new PlayerStats()), TextOf(UpgradesFile));
        PlayAGame(7);
        BuyAnUpgrade();
        Assert.AreEqual(6f, JsonUtility.FromJson<GameStats>(TextOf(StatsFile)).TotalCoins);
        Assert.AreEqual(2f, JsonUtility.FromJson<PlayerStats>(TextOf(UpgradesFile)).GetStatValue("Strength"));
    }

    [Test]
    public void SettingsResetAfterAFailedRead_WritesDefaultsAndLaterSavesWork()
    {
        WriteGoodSaves();
        LoadAll(typeof(IOException), SettingsFile, StatsFile);
        string oldStats = TextOf(StatsFile);

        gameManager.ResetGameSettings();

        Assert.AreEqual(JsonUtility.ToJson(new GameSettings()), TextOf(SettingsFile));
        gameManager.gameSettings.SpawnRate = 4;
        SaveAll();
        Assert.AreEqual(4f, JsonUtility.FromJson<GameSettings>(TextOf(SettingsFile)).SpawnRate);
        Assert.AreEqual(oldStats, TextOf(StatsFile), "A settings reset does not give up the stats");
    }

    [Test]
    public void SavesWorkAgain_OnceTheFilesLoad()
    {
        WriteGoodSaves();
        LoadAll(typeof(IOException), SettingsFile, StatsFile, UpgradesFile);
        LoadAll(typeof(IOException), StatsFile);
        string oldUpgrades = TextOf(UpgradesFile);

        gameManager.playerStats.UpgradeStat("Strength", 1);
        gameManager.gameSettings.SpawnRate = 4;
        SaveAll();
        Assert.AreEqual(oldUpgrades, TextOf(UpgradesFile), "The coins are still unread, so the upgrades wait too");
        Assert.AreEqual(4f, JsonUtility.FromJson<GameSettings>(TextOf(SettingsFile)).SpawnRate);

        LoadAll(typeof(IOException));
        gameManager.gameStats.TotalCoins = 501;
        gameManager.playerStats.UpgradeStat("Strength", 1);
        SaveAll();
        Assert.AreEqual(501f, JsonUtility.FromJson<GameStats>(TextOf(StatsFile)).TotalCoins);
        Assert.AreEqual(4f, JsonUtility.FromJson<PlayerStats>(TextOf(UpgradesFile)).GetStatValue("Strength"));
    }

    [TestCase("")]
    [TestCase("{ not json")]
    public void DamagedFile_IsCopiedAsideResetAndSavedAgain(string damaged)
    {
        File.WriteAllText(PathOf(StatsFile), damaged);
        LogAssert.Expect(LogType.Warning, new Regex(@"gameStats\.json.*Copied it to 'gameStats\.json\.corrupt'"));

        LoadAll(typeof(IOException));

        Assert.AreEqual(damaged, TextOf(StatsFile + ".corrupt"));
        Assert.AreEqual(JsonUtility.ToJson(new GameStats()), TextOf(StatsFile));
        PlayAGame(7);
        Assert.AreEqual(7f, CoinsIn(PathOf(StatsFile)));
    }

    [TestCase(typeof(IOException))]
    [TestCase(typeof(UnauthorizedAccessException))]
    public void DamagedFileThatCannotBeCopied_LoadsDefaultsAndDoesNotClaimACopy(Type error)
    {
        File.WriteAllText(PathOf(StatsFile), "{ not json");
        string copy = PathOf(StatsFile) + ".corrupt";
        File.WriteAllText(copy, "older copy");
        LogAssert.Expect(LogType.Warning, new Regex(@"^(?!.*[Cc]opied).*gameStats\.json.*$", RegexOptions.Singleline));

        // An open handle refuses the copy with IOException, a read-only file with UnauthorizedAccessException
        FileStream handle = error == typeof(IOException) ? new FileStream(copy, FileMode.Open, FileAccess.Read, FileShare.None) : null;
        if (handle == null)
            File.SetAttributes(copy, FileAttributes.ReadOnly);
        try
        {
            Assert.Throws(error, () => File.Copy(PathOf(StatsFile), copy, true), "Setup: the copy must fail");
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
