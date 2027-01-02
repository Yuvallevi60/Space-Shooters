using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[Category("saves")]
public class SaveRepairTests
{
    private string dir;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "SaveRepairTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(dir, true);
    }

    private string WriteSave(string fileName, object data)
    {
        string path = Path.Combine(dir, fileName);
        File.WriteAllText(path, JsonUtility.ToJson(data));
        return path;
    }

    private string WriteUpgrades(PlayerStats upgrades) => WriteSave("progress.json", new Progress { playerStats = upgrades });
    private static PlayerStats LoadUpgrades(string path) => SaveManager.LoadFile<Progress>(path).playerStats;

    private static UpgradableStat Stat(PlayerStats stats, string name) => stats.upgradableStats.Find(s => s.Name == name);

    [Test]
    public void PlayerStats_MissingStat_IsAddedWithDefaultAndOthersKeepSavedValues()
    {
        var saved = new PlayerStats();
        Stat(saved, "Strength").Value = 3;
        saved.upgradableStats.RemoveAll(s => s.Name == "Defense");
        string path = WriteUpgrades(saved);
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*Defense"));

        PlayerStats loaded = LoadUpgrades(path);

        Assert.AreEqual(1f, loaded.GetStatValue("Defense"));
        Assert.AreEqual(1f, Stat(loaded, "Defense").MinValue);
        Assert.AreEqual(5f, Stat(loaded, "Defense").MaxValue);
        Assert.AreEqual(3f, loaded.GetStatValue("Strength"));
        Assert.AreEqual(10f, loaded.GetStatValue("MaxHealth"));
        Assert.AreEqual(1f, loaded.GetStatValue("HealRate"));
    }

    [Test]
    public void PlayerStats_ValueOutsideRange_IsResetToDefault()
    {
        var saved = new PlayerStats();
        Stat(saved, "MaxHealth").Value = 99;
        Stat(saved, "Strength").Value = 4;
        string path = WriteUpgrades(saved);
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*MaxHealth"));

        PlayerStats loaded = LoadUpgrades(path);

        Assert.AreEqual(10f, loaded.GetStatValue("MaxHealth"));
        Assert.AreEqual(4f, loaded.GetStatValue("Strength"));
    }

    [TestCase("SpawnInterval")]
    [TestCase("WorldScale")]
    [TestCase("JoystickSpeed")]
    public void GameSettings_ZeroOrNegativeField_IsResetToDefault(string field)
    {
        var saved = new GameSettings { SpawnInterval = 5, WorldScale = 2, JoystickSpeed = 6 };
        if (field == "SpawnInterval") saved.SpawnInterval = 0;
        if (field == "WorldScale") saved.WorldScale = -1;
        if (field == "JoystickSpeed") saved.JoystickSpeed = 0;
        string path = WriteSave("gameSettings.json", saved);
        LogAssert.Expect(LogType.Warning, new Regex("gameSettings.json.*" + field));

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(path);

        Assert.AreEqual(field == "SpawnInterval" ? 3f : 5f, loaded.SpawnInterval);
        Assert.AreEqual(field == "WorldScale" ? 1f : 2f, loaded.WorldScale);
        Assert.AreEqual(field == "JoystickSpeed" ? 8f : 6f, loaded.JoystickSpeed);
    }

    [Test]
    public void Repair_IsSavedBack_SoTheNextLoadHasNoWarning()
    {
        var saved = new PlayerStats();
        saved.upgradableStats.RemoveAll(s => s.Name == "HealRate");
        string path = WriteUpgrades(saved);
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*HealRate"));
        LoadUpgrades(path);

        PlayerStats reloaded = LoadUpgrades(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(1f, reloaded.GetStatValue("HealRate"));
    }

    [Test]
    public void ValidSaves_LogNothingAndAreNotRewritten()
    {
        string statsPath = WriteUpgrades(new PlayerStats());
        string settingsPath = WriteSave("gameSettings.json", new GameSettings());
        var stamp = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(statsPath, stamp);
        File.SetLastWriteTimeUtc(settingsPath, stamp);

        LoadUpgrades(statsPath);
        SaveManager.LoadFile<GameSettings>(settingsPath);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(stamp, File.GetLastWriteTimeUtc(statsPath));
        Assert.AreEqual(stamp, File.GetLastWriteTimeUtc(settingsPath));
    }

    // QA: a stat upgraded to its max (or left at its min) is valid progress and must survive a load.
    [Test]
    public void PlayerStats_ValueAtMinOrMax_IsKeptAndNotRewritten()
    {
        var saved = new PlayerStats();
        Stat(saved, "Strength").Value = 5;
        Stat(saved, "MaxHealth").Value = 20;
        string path = WriteUpgrades(saved);
        var stamp = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(path, stamp);

        PlayerStats loaded = LoadUpgrades(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(5f, loaded.GetStatValue("Strength"));
        Assert.AreEqual(20f, loaded.GetStatValue("MaxHealth"));
        Assert.AreEqual(1f, loaded.GetStatValue("Defense"));
        Assert.AreEqual(stamp, File.GetLastWriteTimeUtc(path));
    }

    // QA: coins and upgrades share one file (#117), so a part that is missing or null must not cost the player the other part.
    [TestCase("{\"gameStats\":{\"TotalCoins\":500.0}}", 500f, 1f)]
    [TestCase("{\"gameStats\":{\"TotalCoins\":500.0},\"playerStats\":null}", 500f, 1f)]
    [TestCase("{\"playerStats\":STRENGTH_3}", 0f, 3f)]
    [TestCase("{\"gameStats\":null,\"playerStats\":STRENGTH_3}", 0f, 3f)]
    public void Progress_OnePartMissingOrNull_LoadsAndKeepsTheOtherPart(string json, float coins, float strength)
    {
        var upgrades = new PlayerStats();
        Stat(upgrades, "Strength").Value = 3;
        string path = WriteRaw("progress.json", json.Replace("STRENGTH_3", JsonUtility.ToJson(upgrades)));

        Progress loaded = SaveManager.LoadFile<Progress>(path);

        Assert.AreEqual(coins, loaded.gameStats.TotalCoins);
        Assert.AreEqual(strength, loaded.playerStats.GetStatValue("Strength"));
        Assert.AreEqual(10f, loaded.playerStats.GetStatValue("MaxHealth"));
    }

    // QA: AC4 for the settings file too - a repaired gameSettings.json is saved back.
    [Test]
    public void GameSettings_Repair_IsSavedBack_SoTheNextLoadHasNoWarning()
    {
        string path = WriteSave("gameSettings.json", new GameSettings { SpawnInterval = 0 });
        LogAssert.Expect(LogType.Warning, new Regex("gameSettings.json.*SpawnInterval"));
        SaveManager.LoadFile<GameSettings>(path);

        GameSettings reloaded = SaveManager.LoadFile<GameSettings>(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(3f, reloaded.SpawnInterval);
    }

    // #18: a stat saved without MinValue/MaxValue loads as 0/0/0. Min and Max always come from the defaults.
    // JsonUtility reuses the default list entries only when the saved list has the same length,
    // so the bug shows with a shorter list.
    [Test]
    public void PlayerStats_StatWithNoMinOrMax_GetsDefaultRangeAndDefaultValue()
    {
        string path = WriteRaw("progress.json", "{\"playerStats\":{\"upgradableStats\":[{\"Name\":\"Defense\"}]}}");
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*Strength"));
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*Defense"));
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*MaxHealth"));
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*HealRate"));

        PlayerStats loaded = LoadUpgrades(path);

        Assert.AreEqual(1f, loaded.GetStatValue("Defense"));
        Assert.AreEqual(1f, Stat(loaded, "Defense").MinValue);
        Assert.AreEqual(5f, Stat(loaded, "Defense").MaxValue);
    }

    [Test]
    public void PlayerStats_StatWithNoMinOrMax_KeepsValueInsideDefaultRange()
    {
        string path = WriteRaw("progress.json", "{\"playerStats\":{\"upgradableStats\":[{\"Name\":\"Defense\",\"Value\":3}]}}");
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*Strength"));
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*Defense"));
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*MaxHealth"));
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*HealRate"));

        PlayerStats loaded = LoadUpgrades(path);

        Assert.AreEqual(3f, loaded.GetStatValue("Defense"));
        Assert.AreEqual(1f, Stat(loaded, "Defense").MinValue);
        Assert.AreEqual(5f, Stat(loaded, "Defense").MaxValue);
    }

    [Test]
    public void PlayerStats_RangeFromSave_IsReplacedByDefaultRange_AndSavedBack()
    {
        var saved = new PlayerStats();
        Stat(saved, "Defense").MinValue = 0;
        Stat(saved, "Defense").MaxValue = 100;
        Stat(saved, "Defense").Value = 50;
        string path = WriteUpgrades(saved);
        LogAssert.Expect(LogType.Warning, new Regex("progress.json.*Defense"));

        PlayerStats loaded = LoadUpgrades(path);

        Assert.AreEqual(1f, loaded.GetStatValue("Defense"));
        Assert.AreEqual(5f, Stat(loaded, "Defense").MaxValue);
        LoadUpgrades(path);
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void PlayerStats_NaNValue_IsResetToDefault()
    {
        var stats = new PlayerStats();
        Stat(stats, "Strength").Value = float.NaN;

        var repaired = stats.Repair();

        CollectionAssert.AreEqual(new[] { "Strength" }, repaired);
        Assert.AreEqual(1f, stats.GetStatValue("Strength"));
    }

    // #46: a saved setting outside its Settings slider range is clamped on load, like PlayerStats.
    [Category("settings")][Category("saves")]
    [TestCase("JoystickSpeed", 25f, 20f)]
    [TestCase("JoystickSpeed", 2f, 5f)]
    [TestCase("SpawnInterval", 9f, 5f)]
    [TestCase("SpawnInterval", 0.04f, 0.1f)]
    [TestCase("WorldScale", 5f, 3f)]
    [TestCase("WorldScale", 0.5f, 1f)]
    public void GameSettings_ValueOutsideSettingsRange_IsClampedWithOneWarning(string field, float saved, float expected)
    {
        var settings = new GameSettings { JoystickSpeed = 12, SpawnInterval = 2.5f, WorldScale = 2 };
        SetSetting(settings, field, saved);
        string path = WriteSave("gameSettings.json", settings);
        LogAssert.Expect(LogType.Warning, new Regex("gameSettings.json.*" + field));

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(path);

        LogAssert.NoUnexpectedReceived();
        var want = new GameSettings { JoystickSpeed = 12, SpawnInterval = 2.5f, WorldScale = 2 };
        SetSetting(want, field, expected);
        Assert.AreEqual(want.JoystickSpeed, loaded.JoystickSpeed, 1e-5f);
        Assert.AreEqual(want.SpawnInterval, loaded.SpawnInterval, 1e-5f);
        Assert.AreEqual(want.WorldScale, loaded.WorldScale, 1e-5f);
    }

    // The other tests write the file from GameSettings itself, so they would also pass under a new name (#154)
    [Test]
    [Category("settings")][Category("saves")]
    public void GameSettings_SpawnInterval_IsLoadedFromAndSavedUnderItsName()
    {
        string path = WriteRaw("gameSettings.json", "{\"joystickType\":0,\"JoystickSpeed\":12.0,\"SpawnInterval\":2.5,\"WorldScale\":2.0}");

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(path);
        Assert.AreEqual(2.5f, loaded.SpawnInterval);

        loaded.SpawnInterval = 4.5f;
        SaveManager.SaveFile(loaded, path);
        StringAssert.Contains("\"SpawnInterval\":4.5", File.ReadAllText(path));
    }

    // The spawn interval is no longer a setting (#182), and an old file is not converted
    [Test]
    [Category("settings")][Category("saves")]
    public void GameSettings_OldFileWithASpawnInterval_KeepsTheOthers_AndTheNextSaveDropsIt()
    {
        string path = WriteRaw("gameSettings.json", "{\"joystickType\":1,\"JoystickSpeed\":12.0,\"SpawnInterval\":0.6,\"WorldScale\":2.0}");

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(JoystickType.Floating, loaded.joystickType);
        Assert.AreEqual(12f, loaded.JoystickSpeed);
        Assert.AreEqual(2f, loaded.WorldScale);

        SaveManager.SaveFile(loaded, path);
        string saved = File.ReadAllText(path);
        StringAssert.DoesNotContain("SpawnInterval", saved);
        StringAssert.Contains("\"JoystickSpeed\":12", saved);
    }

    // The spawn interval was saved under another name before #145, and an old file is not converted.
    // The old name is in two parts so that a search for it finds only code that still uses it.
    [Test]
    [Category("settings")][Category("saves")]
    public void GameSettings_FileWithTheOldIntervalName_GetsTheDefaultAndKeepsTheOthers()
    {
        string path = WriteRaw("gameSettings.json", "{\"joystickType\":1,\"JoystickSpeed\":12.0,\"Spawn" + "Rate\":2.5,\"WorldScale\":2.0}");

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(3f, loaded.SpawnInterval);
        Assert.AreEqual(JoystickType.Floating, loaded.joystickType);
        Assert.AreEqual(12f, loaded.JoystickSpeed);
        Assert.AreEqual(2f, loaded.WorldScale);
    }

    [Test]
    [Category("settings")][Category("saves")]
    public void GameSettings_SpawnIntervalNotOnATenth_IsRoundedWithOneWarning()
    {
        string path = WriteSave("gameSettings.json", new GameSettings { SpawnInterval = 2.37f });
        LogAssert.Expect(LogType.Warning, new Regex("gameSettings.json.*SpawnInterval"));

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(2.4f, loaded.SpawnInterval);
    }

    [Category("settings")][Category("saves")]
    [TestCase("JoystickSpeed", 20f)]
    [TestCase("SpawnInterval", 5f)]
    [TestCase("WorldScale", 3f)]
    public void GameSettings_PositiveInfinity_IsClampedToTheMaximum(string field, float max)
    {
        var settings = new GameSettings();
        SetSetting(settings, field, float.PositiveInfinity);

        var repaired = settings.Repair();

        CollectionAssert.AreEqual(new[] { field }, repaired);
        Assert.AreEqual(max, GetSetting(settings, field));
    }

    [Category("settings")][Category("saves")]
    [TestCase("JoystickSpeed", 8f)]
    [TestCase("SpawnInterval", 3f)]
    [TestCase("WorldScale", 1f)]
    public void GameSettings_NaN_IsResetToDefault(string field, float defaultValue)
    {
        var settings = new GameSettings();
        SetSetting(settings, field, float.NaN);

        var repaired = settings.Repair();

        CollectionAssert.AreEqual(new[] { field }, repaired);
        Assert.AreEqual(defaultValue, GetSetting(settings, field));
    }

    [Test]
    [Category("settings")][Category("saves")]
    public void GameSettings_ClampedFile_IsWrittenOnce_AndTheNextLoadLogsAndWritesNothing()
    {
        string path = WriteSave("gameSettings.json", new GameSettings { WorldScale = 5, SpawnInterval = 2.37f });
        var stamp = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(path, stamp);
        LogAssert.Expect(LogType.Warning, new Regex("gameSettings.json.*SpawnInterval"));
        LogAssert.Expect(LogType.Warning, new Regex("gameSettings.json.*WorldScale"));

        SaveManager.LoadFile<GameSettings>(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreNotEqual(stamp, File.GetLastWriteTimeUtc(path));
        GameSettings onDisk = JsonUtility.FromJson<GameSettings>(File.ReadAllText(path));
        Assert.AreEqual(3f, onDisk.WorldScale);
        Assert.AreEqual(2.4f, onDisk.SpawnInterval);

        File.SetLastWriteTimeUtc(path, stamp);
        SaveManager.LoadFile<GameSettings>(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(stamp, File.GetLastWriteTimeUtc(path));
    }

    [Category("settings")][Category("saves")]
    [TestCase(5f, 0.1f, 1f)]
    [TestCase(20f, 5f, 3f)]
    public void GameSettings_ValuesAtTheRangeBounds_AreKeptAndNotRewritten(float joystickSpeed, float spawnInterval, float worldScale)
    {
        string path = WriteSave("gameSettings.json", new GameSettings { JoystickSpeed = joystickSpeed, SpawnInterval = spawnInterval, WorldScale = worldScale });
        var stamp = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(path, stamp);

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(joystickSpeed, loaded.JoystickSpeed);
        Assert.AreEqual(spawnInterval, loaded.SpawnInterval);
        Assert.AreEqual(worldScale, loaded.WorldScale);
        Assert.AreEqual(stamp, File.GetLastWriteTimeUtc(path));
    }

    private static void SetSetting(GameSettings settings, string field, float value)
    {
        if (field == "JoystickSpeed") settings.JoystickSpeed = value;
        if (field == "SpawnInterval") settings.SpawnInterval = value;
        if (field == "WorldScale") settings.WorldScale = value;
    }

    private static float GetSetting(GameSettings settings, string field) => field switch
    {
        "JoystickSpeed" => settings.JoystickSpeed,
        "SpawnInterval" => settings.SpawnInterval,
        _ => settings.WorldScale
    };

    private string WriteRaw(string fileName, string json)
    {
        string path = Path.Combine(dir, fileName);
        File.WriteAllText(path, json);
        return path;
    }
}
