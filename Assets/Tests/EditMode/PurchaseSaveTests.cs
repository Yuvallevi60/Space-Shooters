using System;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

// A purchase is on the device whole or not at all: after a restart the player has the coins or the upgrade.
// A folder named "progress.json.tmp" blocks the write, as on a device whose storage is full; what is on the
// disk is then the same as when the app is killed before the write.
// The coins, the purchase and the restart all go through the game's own code. Awake and OnEnable are called by hand.
[Category("saves")]
public class PurchaseSaveTests
{
    // As in MainMenu.unity
    private const float Price = 10;
    private const float UpgradeValue = 1;

    private string dir;
    private float timeScale;
    private GameObject managers;
    private GameObject menuRoot;
    private UpgradesMenu menu;
    private Transform container;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "PurchaseSaveTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        SaveManager.SaveFolder = dir;
        timeScale = Time.timeScale;
    }

    [TearDown]
    public void TearDown()
    {
        CloseApp();
        Time.timeScale = timeScale;
        SaveManager.SaveFolder = null;
        Directory.Delete(dir, true);
    }

    // The managers as the game creates them at startup; GameManager.Awake loads the saves
    private void StartApp()
    {
        managers = new GameObject("Managers");
        EventManager.Instance = managers.AddComponent<EventManager>();
        typeof(SaveManager).GetProperty("Instance").SetValue(null, managers.AddComponent<SaveManager>());
        GameManager gameManager = managers.AddComponent<GameManager>();
        gameManager.loadScene = _ => { };
        Call(gameManager, "Awake");
    }

    private void CloseApp()
    {
        if (menuRoot != null)
            UnityEngine.Object.DestroyImmediate(menuRoot);
        if (managers != null)
        {
            Call(managers.GetComponent<GameManager>(), "OnDestroy");
            UnityEngine.Object.DestroyImmediate(managers);
        }
        GameManager.Instance = null;
        EventManager.Instance = null;
        typeof(SaveManager).GetProperty("Instance").SetValue(null, null);
    }

    private static void Call(object target, string method)
    {
        target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);
    }

    private static void PlayAGameAndCollect(int coins, int score = 0)
    {
        GameManager.Instance.StartGame();
        GameManager.Instance.SceneLoaded(1); // PlayScene
        GameManager.Instance.currentPlayStats.Coins = coins;
        GameManager.Instance.currentPlayStats.Score = score;
        GameManager.Instance.GameOver();
        GameManager.Instance.ReturnToMenu();
    }

    private static T AddChild<T>(Transform parent, string name) where T : Component
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent);
        return child.AddComponent<T>();
    }

    private void SetField(string name, object value)
    {
        typeof(UpgradesMenu).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(menu, value);
    }

    private void OpenUpgradesMenu()
    {
        menuRoot = new GameObject("UpgradesMenu");
        menu = menuRoot.AddComponent<UpgradesMenu>();

        var template = new GameObject("Template").transform;
        template.SetParent(menuRoot.transform);
        AddChild<TextMeshProUGUI>(template, "Name");
        AddChild<TextMeshProUGUI>(template, "Value");
        AddChild<Slider>(template, "Slider");
        AddChild<Button>(template, "Button");
        container = new GameObject("Container").transform;
        container.SetParent(menuRoot.transform);

        SetField("updateTemplate", template);
        SetField("updatesContainer", container);
        SetField("_coinsAmount", AddChild<TextMeshProUGUI>(menuRoot.transform, "Coins"));
        SetField("_upgradePrice", Price);
        SetField("_upgradeValue", UpgradeValue);
        Call(menu, "Awake");
        Call(menu, "OnEnable");
    }

    private void PressUpgrade(string statName)
    {
        foreach (Transform field in container)
        {
            if (field.Find("Name").GetComponent<TextMeshProUGUI>().text == statName)
            {
                field.Find("Button").GetComponent<Button>().onClick.Invoke();
                return;
            }
        }
        Assert.Fail("No upgrade field for " + statName);
    }

    private static void ResetStats()
    {
        var root = new GameObject("StatsMenu");
        StatsMenu stats = root.AddComponent<StatsMenu>();
        foreach (string label in new[] { "gamesPlayed", "recordScore", "totalCoins", "spentCoins", "enemiesKilled" })
        {
            typeof(StatsMenu).GetField(label, BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(stats, AddChild<TextMeshProUGUI>(root.transform, label));
        }
        stats.ResetGameStats();
        UnityEngine.Object.DestroyImmediate(root);
    }

    // The action must save exactly once
    private void WithWritesRefused(Action action)
    {
        LogAssert.Expect(LogType.Error, new Regex("SaveManager: could not save 'progress.json'"));
        string blocker = Path.Combine(dir, "progress.json.tmp");
        Directory.CreateDirectory(blocker);
        action();
        Directory.Delete(blocker);
        LogAssert.NoUnexpectedReceived();
    }

    private void RestartApp()
    {
        CloseApp();
        StartApp();
    }

    private static void AssertProgress(float coins, float spent, int record, float strength)
    {
        Assert.AreEqual(coins, Coins, "Coins");
        Assert.AreEqual(spent, GameManager.Instance.gameStats.SpentCoins, "Spent Coins");
        Assert.AreEqual(record, GameManager.Instance.gameStats.RecordScore, "Record");
        Assert.AreEqual(strength, Strength, "Strength");
    }

    private static float Coins => GameManager.Instance.gameStats.TotalCoins;
    private static float Strength => GameManager.Instance.playerStats.GetStatValue("Strength");

    [Test]
    public void Buy_WhenTheUpgradeCannotBeWritten_TheCoinsAreNotLostAfterARestart()
    {
        StartApp();
        PlayAGameAndCollect(10);
        CloseApp();
        StartApp();
        Assert.AreEqual(10f, Coins, "Setup: the collected coins are saved");
        Assert.AreEqual(1f, Strength, "Setup: no upgrade yet");

        OpenUpgradesMenu();
        WithWritesRefused(() => PressUpgrade("Strength"));
        CloseApp();
        StartApp();

        float expectedCoins = Strength > 1f ? 10f - Price : 10f;
        Assert.AreEqual(expectedCoins, Coins, $"After a restart Strength is {Strength}, so the coins must be {expectedCoins}");
    }

    [Test]
    public void StatsReset_WhenItCannotBeWritten_ARestartHasAllTheOldProgress()
    {
        StartApp();
        PlayAGameAndCollect(30, 90);
        OpenUpgradesMenu();
        PressUpgrade("Strength");
        RestartApp();
        AssertProgress(20, 10, 90, 2);

        WithWritesRefused(ResetStats);
        RestartApp();

        AssertProgress(20, 10, 90, 2);
    }

    [Test]
    public void Buy_WhenItCannotBeWritten_ARestartHasAllTheOldProgress()
    {
        StartApp();
        PlayAGameAndCollect(30, 90);
        OpenUpgradesMenu();
        PressUpgrade("Strength");

        WithWritesRefused(() => PressUpgrade("Strength"));
        AssertProgress(10, 20, 90, 3); // still there until the restart
        RestartApp();

        AssertProgress(20, 10, 90, 2);
    }

    [Test]
    public void BuyAndStatsReset_WhenTheyAreWritten_ARestartHasTheNewProgress()
    {
        StartApp();
        PlayAGameAndCollect(30, 90);
        OpenUpgradesMenu();

        PressUpgrade("Strength");
        RestartApp();
        AssertProgress(20, 10, 90, 2);

        ResetStats();
        RestartApp();
        AssertProgress(0, 0, 0, 1);
    }
}
