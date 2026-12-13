using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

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

    private static UpgradableStat Stat(PlayerStats stats, string name) => stats.upgradableStats.Find(s => s.Name == name);

    [Test]
    public void PlayerStats_MissingStat_IsAddedWithDefaultAndOthersKeepSavedValues()
    {
        var saved = new PlayerStats();
        Stat(saved, "Strength").Value = 3;
        saved.upgradableStats.RemoveAll(s => s.Name == "Defense");
        string path = WriteSave("playerStats.json", saved);
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*Defense"));

        PlayerStats loaded = SaveManager.LoadFile<PlayerStats>(path);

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
        string path = WriteSave("playerStats.json", saved);
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*MaxHealth"));

        PlayerStats loaded = SaveManager.LoadFile<PlayerStats>(path);

        Assert.AreEqual(10f, loaded.GetStatValue("MaxHealth"));
        Assert.AreEqual(4f, loaded.GetStatValue("Strength"));
    }

    [TestCase("SpawnRate")]
    [TestCase("WorldScale")]
    [TestCase("JoystickSpeed")]
    public void GameSettings_ZeroOrNegativeField_IsResetToDefault(string field)
    {
        var saved = new GameSettings { SpawnRate = 5, WorldScale = 2, JoystickSpeed = 6 };
        if (field == "SpawnRate") saved.SpawnRate = 0;
        if (field == "WorldScale") saved.WorldScale = -1;
        if (field == "JoystickSpeed") saved.JoystickSpeed = 0;
        string path = WriteSave("gameSettings.json", saved);
        LogAssert.Expect(LogType.Warning, new Regex("gameSettings.json.*" + field));

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(path);

        Assert.AreEqual(field == "SpawnRate" ? 3f : 5f, loaded.SpawnRate);
        Assert.AreEqual(field == "WorldScale" ? 1f : 2f, loaded.WorldScale);
        Assert.AreEqual(field == "JoystickSpeed" ? 8f : 6f, loaded.JoystickSpeed);
    }

    [Test]
    public void Repair_IsSavedBack_SoTheNextLoadHasNoWarning()
    {
        var saved = new PlayerStats();
        saved.upgradableStats.RemoveAll(s => s.Name == "HealRate");
        string path = WriteSave("playerStats.json", saved);
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*HealRate"));
        SaveManager.LoadFile<PlayerStats>(path);

        PlayerStats reloaded = SaveManager.LoadFile<PlayerStats>(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(1f, reloaded.GetStatValue("HealRate"));
    }

    [Test]
    public void ValidSaves_LogNothingAndAreNotRewritten()
    {
        string statsPath = WriteSave("playerStats.json", new PlayerStats());
        string settingsPath = WriteSave("gameSettings.json", new GameSettings());
        var stamp = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(statsPath, stamp);
        File.SetLastWriteTimeUtc(settingsPath, stamp);

        SaveManager.LoadFile<PlayerStats>(statsPath);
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
        string path = WriteSave("playerStats.json", saved);
        var stamp = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(path, stamp);

        PlayerStats loaded = SaveManager.LoadFile<PlayerStats>(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(5f, loaded.GetStatValue("Strength"));
        Assert.AreEqual(20f, loaded.GetStatValue("MaxHealth"));
        Assert.AreEqual(1f, loaded.GetStatValue("Defense"));
        Assert.AreEqual(stamp, File.GetLastWriteTimeUtc(path));
    }

    // QA: AC4 for the settings file too - a repaired gameSettings.json is saved back.
    [Test]
    public void GameSettings_Repair_IsSavedBack_SoTheNextLoadHasNoWarning()
    {
        string path = WriteSave("gameSettings.json", new GameSettings { SpawnRate = 0 });
        LogAssert.Expect(LogType.Warning, new Regex("gameSettings.json.*SpawnRate"));
        SaveManager.LoadFile<GameSettings>(path);

        GameSettings reloaded = SaveManager.LoadFile<GameSettings>(path);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(3f, reloaded.SpawnRate);
    }

    // #18: a stat saved without MinValue/MaxValue loads as 0/0/0. Min and Max always come from the defaults.
    [Test]
    public void PlayerStats_StatWithNoMinOrMax_GetsDefaultRangeAndDefaultValue()
    {
        string path = WriteRaw("playerStats.json",
            "{\"upgradableStats\":[{\"Name\":\"Strength\"},{\"Name\":\"Defense\"},{\"Name\":\"MaxHealth\"},{\"Name\":\"HealRate\"}]}");
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*Defense"));
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*Strength"));
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*MaxHealth"));
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*HealRate"));

        PlayerStats loaded = SaveManager.LoadFile<PlayerStats>(path);

        Assert.AreEqual(1f, loaded.GetStatValue("Defense"));
        Assert.AreEqual(1f, Stat(loaded, "Defense").MinValue);
        Assert.AreEqual(5f, Stat(loaded, "Defense").MaxValue);
        Assert.AreEqual(10f, loaded.GetStatValue("MaxHealth"));
        Assert.AreEqual(20f, Stat(loaded, "MaxHealth").MaxValue);
    }

    [Test]
    public void PlayerStats_StatWithNoMinOrMax_KeepsValueInsideDefaultRange()
    {
        string path = WriteRaw("playerStats.json", "{\"upgradableStats\":[{\"Name\":\"Defense\",\"Value\":3}]}");
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*Defense"));
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*Strength"));
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*MaxHealth"));
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*HealRate"));

        PlayerStats loaded = SaveManager.LoadFile<PlayerStats>(path);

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
        string path = WriteSave("playerStats.json", saved);
        LogAssert.Expect(LogType.Warning, new Regex("playerStats.json.*Defense"));

        PlayerStats loaded = SaveManager.LoadFile<PlayerStats>(path);

        Assert.AreEqual(1f, loaded.GetStatValue("Defense"));
        Assert.AreEqual(5f, Stat(loaded, "Defense").MaxValue);
        SaveManager.LoadFile<PlayerStats>(path);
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

    private string WriteRaw(string fileName, string json)
    {
        string path = Path.Combine(dir, fileName);
        File.WriteAllText(path, json);
        return path;
    }
}
