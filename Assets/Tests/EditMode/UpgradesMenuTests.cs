using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// After a purchase the slider and the label show the stat's real value, whatever the size of an upgrade is (#72).
// The scene's upgrade is 1; these tests use 2 so a slider that only steps by one shows.
// The menu is built like MainMenu.unity has it (a template with Name, Value, Slider and Button); Awake and OnEnable are called by hand.
[Category("upgrades")]
public class UpgradesMenuTests
{
    private string dir;
    private GameObject root;
    private GameObject managers;
    private GameManager gameManager;
    private UpgradesMenu menu;
    private TextMeshProUGUI coinsLabel;
    private Transform container;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "UpgradesMenuTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        SaveManager.SaveFolder = dir;

        // EditMode runs no Awake, so wire the singletons by hand; GameManager.Awake would load real saves.
        managers = new GameObject("Managers");
        typeof(SaveManager).GetProperty("Instance").SetValue(null, managers.AddComponent<SaveManager>());
        gameManager = managers.AddComponent<GameManager>();
        GameManager.Instance = gameManager;
        gameManager.playerStats = new PlayerStats();
        gameManager.gameStats = new GameStats { TotalCoins = 10 };

        root = new GameObject("UpgradesMenuTests");
        menu = root.AddComponent<UpgradesMenu>();

        var template = new GameObject("Template").transform;
        template.SetParent(root.transform);
        AddChild<TextMeshProUGUI>(template, "Name");
        AddChild<TextMeshProUGUI>(template, "Value");
        AddChild<Slider>(template, "Slider");
        AddChild<Button>(template, "Button");

        container = new GameObject("Container").transform;
        container.SetParent(root.transform);
        coinsLabel = AddChild<TextMeshProUGUI>(root.transform, "Coins");

        SetField("updateTemplate", template);
        SetField("updatesContainer", container);
        SetField("_coinsAmount", coinsLabel);
        SetField("_upgradePrice", 1f);
        SetField("_upgradeValue", 2f);
    }

    [TearDown]
    public void TearDown()
    {
        GameManager.Instance = null;
        typeof(SaveManager).GetProperty("Instance").SetValue(null, null);
        UnityEngine.Object.DestroyImmediate(root);
        UnityEngine.Object.DestroyImmediate(managers);
        SaveManager.SaveFolder = null;
        Directory.Delete(dir, true);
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

    private void Call(string method)
    {
        typeof(UpgradesMenu).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(menu, null);
    }

    private Transform Open(string statName)
    {
        Call("Awake");
        Call("OnEnable");
        foreach (Transform field in container)
        {
            if (field.Find("Name").GetComponent<TextMeshProUGUI>().text == statName)
                return field;
        }
        Assert.Fail("No upgrade field for " + statName);
        return null;
    }

    private static Slider SliderOf(Transform field) => field.Find("Slider").GetComponent<Slider>();
    private static string LabelOf(Transform field) => field.Find("Value").GetComponent<TextMeshProUGUI>().text;
    private static void Press(Transform field) => field.Find("Button").GetComponent<Button>().onClick.Invoke();

    private UpgradableStat Stat(string statName) => gameManager.playerStats.upgradableStats.Find(s => s.Name == statName);

    [Test]
    public void Buy_ShowsTheStatsRealValueInTheLabelAndTheSlider()
    {
        Transform field = Open("Strength"); // 1, range 1..5

        Press(field);

        Assert.AreEqual(3, Stat("Strength").Value);
        Assert.AreEqual("3", LabelOf(field));
        Assert.AreEqual(3, SliderOf(field).value, 1e-5f);
    }

    [Test]
    public void Buy_PastTheMaximum_ShowsTheMaximumInTheLabelAndTheSlider()
    {
        Stat("Strength").Value = 4;
        Transform field = Open("Strength");

        Press(field);

        Assert.AreEqual(5, Stat("Strength").Value);
        Assert.AreEqual("5", LabelOf(field));
        Assert.AreEqual(5, SliderOf(field).value, 1e-5f);
    }

    [Test]
    public void Press_WithoutEnoughCoins_ChangesNothingAndTakesNoCoins()
    {
        gameManager.gameStats.TotalCoins = 0;
        Transform field = Open("Strength");

        Press(field);

        Assert.AreEqual(1, Stat("Strength").Value);
        Assert.AreEqual("1", LabelOf(field));
        Assert.AreEqual(1, SliderOf(field).value, 1e-5f);
        Assert.AreEqual(0, gameManager.gameStats.TotalCoins);
    }

    [Test]
    public void Press_OnAStatAtItsMaximum_ChangesNothingAndTakesNoCoins()
    {
        Stat("Strength").Value = 5;
        Transform field = Open("Strength");

        Press(field);

        Assert.AreEqual("5", LabelOf(field));
        Assert.AreEqual(5, SliderOf(field).value, 1e-5f);
        Assert.AreEqual(10, gameManager.gameStats.TotalCoins);
    }

    [Test]
    public void Open_ShowsTheStatsByNormalWords()
    {
        Call("Awake");
        Call("OnEnable");

        var names = new List<string>();
        foreach (Transform field in container)
            names.Add(field.Find("Name").GetComponent<TextMeshProUGUI>().text);

        CollectionAssert.AreEqual(new[] { "Strength", "Defense", "Max Health", "Heal Rate" }, names);
    }

    // The shown name is not the key of the stat: the save file keeps the key (#135)
    [TestCase("Max Health", "MaxHealth", 12)]
    [TestCase("Heal Rate", "HealRate", 3)]
    public void Buy_RaisesTheStatAndSavesItUnderItsKey(string shownName, string key, float expected)
    {
        Transform field = Open(shownName);

        Press(field);

        Assert.AreEqual(expected, Stat(key).Value);
        var saved = JsonUtility.FromJson<Progress>(File.ReadAllText(Path.Combine(dir, "progress.json")));
        Assert.AreEqual(expected, saved.playerStats.GetStatValue(key));
    }
}
