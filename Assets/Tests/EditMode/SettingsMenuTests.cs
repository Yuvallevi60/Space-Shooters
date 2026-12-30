using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Opening Settings or pressing Reset must not write the settings file more than needed, and one change by the player writes once (#42).
// The controls are built like MainMenu.unity has them (range 0..1, value 0, change handler wired), and Start is called by hand.
[Category("settings")][Category("saves")]
public class SettingsMenuTests
{
    private GameObject root;
    private GameManager gameManager;
    private SettingsMenu menu;
    private TMP_Dropdown joystickType;
    private Slider joystickSpeed;
    private Slider spawnInterval;
    private Slider worldScale;
    private TextMeshProUGUI joystickSpeedLabel;
    private TextMeshProUGUI spawnIntervalLabel;
    private TextMeshProUGUI worldScaleLabel;
    private List<GameSettings> saves;

    [SetUp]
    public void SetUp()
    {
        root = new GameObject("SettingsMenuTests");
        gameManager = root.AddComponent<GameManager>();
        GameManager.Instance = gameManager;
        // Not the defaults, so a control left at its scene value or reset by mistake shows
        gameManager.gameSettings = new GameSettings
        {
            joystickType = JoystickType.Floating,
            JoystickSpeed = 12,
            SpawnInterval = 2.5f,
            WorldScale = 2
        };
        saves = new List<GameSettings>();
        gameManager.saveGameSettings = settings =>
        {
            saves.Add(Copy(settings));
            return true;
        };

        menu = root.AddComponent<SettingsMenu>();
        joystickType = AddChild<TMP_Dropdown>("JoystickType");
        joystickType.options = new List<TMP_Dropdown.OptionData>
        {
            new TMP_Dropdown.OptionData("Floating"),
            new TMP_Dropdown.OptionData("Dynamic")
        };
        joystickSpeed = AddSlider("JoystickSpeed", true);
        spawnInterval = AddSlider("SpawnInterval", false);
        worldScale = AddSlider("WorldScale", true);
        joystickSpeedLabel = AddChild<TextMeshProUGUI>("JoystickSpeedLabel");
        spawnIntervalLabel = AddChild<TextMeshProUGUI>("SpawnIntervalLabel");
        worldScaleLabel = AddChild<TextMeshProUGUI>("WorldScaleLabel");

        SetField("joystickType", joystickType);
        SetField("joystickSpeedSlider", joystickSpeed);
        SetField("_joystickSpeed", joystickSpeedLabel);
        SetField("spawnIntervalSlider", spawnInterval);
        SetField("_spawnInterval", spawnIntervalLabel);
        SetField("worldScaleSlider", worldScale);
        SetField("_worldScale", worldScaleLabel);

        // The handlers MainMenu.unity wires on the controls
        joystickType.onValueChanged.AddListener(menu.SetJoystickType);
        joystickSpeed.onValueChanged.AddListener(menu.SetJoystickSpeed);
        spawnInterval.onValueChanged.AddListener(menu.SetSpawnInterval);
        worldScale.onValueChanged.AddListener(menu.SetWorldScale);
    }

    [TearDown]
    public void TearDown()
    {
        GameManager.Instance = null;
        Object.DestroyImmediate(root);
    }

    private static GameSettings Copy(GameSettings s) => new GameSettings
    {
        joystickType = s.joystickType,
        JoystickSpeed = s.JoystickSpeed,
        SpawnInterval = s.SpawnInterval,
        WorldScale = s.WorldScale
    };

    private T AddChild<T>(string name) where T : Component
    {
        var child = new GameObject(name);
        child.transform.SetParent(root.transform);
        return child.AddComponent<T>();
    }

    private Slider AddSlider(string name, bool wholeNumbers)
    {
        var slider = AddChild<Slider>(name);
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.wholeNumbers = wholeNumbers;
        slider.value = 0;
        return slider;
    }

    private void SetField(string name, object value)
    {
        typeof(SettingsMenu).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(menu, value);
    }

    // Unity calls Start when the Settings panel scene is first updated; EditMode does not
    private void Open()
    {
        typeof(SettingsMenu).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(menu, null);
    }

    private void AssertControlsShow(JoystickType type, float speed, float spawn, float scale)
    {
        Assert.AreEqual(type == JoystickType.Floating ? 0 : 1, joystickType.value);
        Assert.AreEqual(speed, joystickSpeed.value, 1e-5f);
        Assert.AreEqual(speed.ToString(), joystickSpeedLabel.text);
        Assert.AreEqual(spawn, spawnInterval.value, 1e-5f);
        Assert.AreEqual($"{spawn} s", spawnIntervalLabel.text);
        Assert.AreEqual(scale, worldScale.value, 1e-5f);
        Assert.AreEqual(scale.ToString(), worldScaleLabel.text);
    }

    [Test]
    public void Open_WritesNoSave_AndTheControlsShowTheSavedValues()
    {
        Open();

        Assert.AreEqual(0, saves.Count);
        AssertControlsShow(JoystickType.Floating, 12, 2.5f, 2);
        Assert.AreEqual(12, gameManager.gameSettings.JoystickSpeed);
        Assert.AreEqual(2.5f, gameManager.gameSettings.SpawnInterval);
        Assert.AreEqual(2, gameManager.gameSettings.WorldScale);
    }

    [Test]
    public void Reset_WritesOneSave_AndTheControlsShowTheDefaults()
    {
        Open();
        saves.Clear();

        menu.ResetGameSettings();

        Assert.AreEqual(1, saves.Count);
        Assert.AreEqual(JoystickType.Dynamic, saves[0].joystickType);
        Assert.AreEqual(8, saves[0].JoystickSpeed);
        Assert.AreEqual(3, saves[0].SpawnInterval);
        Assert.AreEqual(1, saves[0].WorldScale);
        AssertControlsShow(JoystickType.Dynamic, 8, 3, 1);
    }

    [Test]
    public void ChangeJoystickType_WritesOneSaveWithTheNewValue()
    {
        Open();
        saves.Clear();

        joystickType.value = 1;

        Assert.AreEqual(1, saves.Count);
        Assert.AreEqual(JoystickType.Dynamic, saves[0].joystickType);
    }

    [Test]
    public void ChangeJoystickSpeed_WritesOneSaveWithTheNewValue()
    {
        Open();
        saves.Clear();

        joystickSpeed.value = 15;

        Assert.AreEqual(1, saves.Count);
        Assert.AreEqual(15, saves[0].JoystickSpeed);
        Assert.AreEqual("15", joystickSpeedLabel.text);
    }

    [Test]
    public void ChangeSpawnInterval_WritesOneSave_RoundedToATenth()
    {
        Open();
        saves.Clear();

        spawnInterval.value = 2.34f;

        Assert.AreEqual(1, saves.Count);
        Assert.AreEqual(2.3f, saves[0].SpawnInterval, 1e-5f);
        Assert.AreEqual(2.3f, spawnInterval.value, 1e-5f);
        Assert.AreEqual($"{2.3f} s", spawnIntervalLabel.text);
    }

    [Test]
    public void ChangeWorldScale_WritesOneSaveWithTheNewValue()
    {
        Open();
        saves.Clear();

        worldScale.value = 3;

        Assert.AreEqual(1, saves.Count);
        Assert.AreEqual(3, saves[0].WorldScale);
        Assert.AreEqual("3", worldScaleLabel.text);
    }

    // #46: a clamped and rounded loaded file shows the same values in Settings as the game uses.
    [Test]
    public void Open_AfterALoadedFileIsRepaired_TheControlsShowTheValuesTheGameUses()
    {
        gameManager.gameSettings = new GameSettings
        {
            joystickType = JoystickType.Floating,
            JoystickSpeed = 25,
            SpawnInterval = 2.37f,
            WorldScale = 5
        };
        gameManager.gameSettings.Repair();

        Open();

        Assert.AreEqual(0, saves.Count);
        AssertControlsShow(JoystickType.Floating, 20, 2.4f, 3);
        Assert.AreEqual(joystickSpeed.value, gameManager.gameSettings.JoystickSpeed);
        Assert.AreEqual(spawnInterval.value, gameManager.gameSettings.SpawnInterval);
        Assert.AreEqual(worldScale.value, gameManager.gameSettings.WorldScale);
    }

    [Test]
    public void Open_SliderRangesComeFromGameSettings()
    {
        Open();

        Assert.AreEqual(GameSettings.JoystickSpeedMin, joystickSpeed.minValue);
        Assert.AreEqual(GameSettings.JoystickSpeedMax, joystickSpeed.maxValue);
        Assert.AreEqual(GameSettings.SpawnIntervalMin, spawnInterval.minValue);
        Assert.AreEqual(GameSettings.SpawnIntervalMax, spawnInterval.maxValue);
        Assert.AreEqual(GameSettings.WorldScaleMin, worldScale.minValue);
        Assert.AreEqual(GameSettings.WorldScaleMax, worldScale.maxValue);
    }
}
