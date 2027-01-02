using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// When the swap of the temp file fails and the direct write that replaces it fails too,
// the player must still have a complete save: the old one or the new one.
[Category("saves")]
public class InterruptedFallbackSaveTests
{
    private string dir;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "InterruptedFallbackSaveTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
    }

    [TearDown]
    public void TearDown()
    {
        LogAssert.ignoreFailingMessages = false;
        Directory.Delete(dir, true);
    }

    [Test]
    public void SaveFile_WhenSwapAndDirectWriteFail_NextLoadStillHasTheCoins()
    {
        string path = Path.Combine(dir, "gameStats.json");
        SaveManager.SaveFile(new GameStats { TotalCoins = 400 }, path);
        Assert.AreEqual(400f, SaveManager.LoadFile<GameStats>(path).TotalCoins, "setup: the first save is good");

        // How many errors a failed save logs is not what this test is about.
        LogAssert.ignoreFailingMessages = true;

        // Another reader has the save open, so it cannot be swapped, and holds a lock on its bytes,
        // so a write into it fails.
        using (var reader = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            reader.Lock(0, 4096);
            SaveManager.SaveFile(new GameStats { TotalCoins = 500 }, path);
            reader.Unlock(0, 4096);
        }

        // The next launch
        float coins = SaveManager.LoadFile<GameStats>(path).TotalCoins;

        Assert.That(coins, Is.EqualTo(400f).Or.EqualTo(500f), "the old or the new save must survive a failed save");
    }

    private string SettingsPath => Path.Combine(dir, "gameSettings.json");
    private string TempPath => SettingsPath + ".tmp";
    private string CorruptPath => SettingsPath + ".corrupt";

    private static string SettingsJson(float joystickSpeed) => JsonUtility.ToJson(new GameSettings { JoystickSpeed = joystickSpeed });
    private static readonly string CutOffJson = SettingsJson(14).Substring(0, 30);

    private float LoadedJoystickSpeed() => SaveManager.LoadFile<GameSettings>(SettingsPath).JoystickSpeed;

    private static void ExpectOneWarning(string pattern) =>
        LogAssert.Expect(LogType.Warning, new Regex(@"gameSettings\.json.*" + pattern));

    private static string DamagedSave(string state) => state == "empty" ? "" : CutOffJson;

    [Test]
    public void MissingOrDamagedSave_IsRecoveredFromTheTempFile([Values("missing", "empty", "cut off")] string state)
    {
        if (state != "missing")
            File.WriteAllText(SettingsPath, DamagedSave(state));
        File.WriteAllText(TempPath, SettingsJson(12));
        ExpectOneWarning(@"recovered.*gameSettings\.json\.tmp");

        Assert.AreEqual(12f, LoadedJoystickSpeed());
        Assert.AreEqual(12f, LoadedJoystickSpeed(), "The second load");

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(SettingsJson(12), File.ReadAllText(SettingsPath));
        Assert.AreEqual(SettingsJson(12), File.ReadAllText(TempPath), "The temp file stays until the next save");
        if (state == "missing")
            Assert.IsFalse(File.Exists(CorruptPath));
        else
            Assert.AreEqual(DamagedSave(state), File.ReadAllText(CorruptPath));
    }

    [Test]
    public void ValidSave_IgnoresTheTempFile()
    {
        File.WriteAllText(SettingsPath, SettingsJson(14));
        File.WriteAllText(TempPath, SettingsJson(12));

        Assert.AreEqual(14f, LoadedJoystickSpeed());

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(SettingsJson(14), File.ReadAllText(SettingsPath));
    }

    [Test]
    public void SaveThatCannotBeRead_IgnoresTheTempFile()
    {
        File.WriteAllText(SettingsPath, SettingsJson(14));
        File.WriteAllText(TempPath, SettingsJson(12));
        LogAssert.Expect(LogType.Error, new Regex(@"could not read 'gameSettings\.json'"));

        using (new FileStream(SettingsPath, FileMode.Open, FileAccess.Read, FileShare.None))
            Assert.AreEqual(8f, LoadedJoystickSpeed(), "The default");

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(SettingsJson(14), File.ReadAllText(SettingsPath));
    }

    [Test]
    public void DamagedSaveWithoutAGoodTempFile_IsCopiedAsideAndReset(
        [Values("empty", "cut off")] string state,
        [Values("missing", "empty", "cut off", "locked")] string temp)
    {
        File.WriteAllText(SettingsPath, DamagedSave(state));
        if (temp != "missing")
            File.WriteAllText(TempPath, temp == "locked" ? SettingsJson(12) : DamagedSave(temp));
        ExpectOneWarning("reset to defaults");
        // A locked temp file also makes the save of the defaults fail
        if (temp == "locked")
            LogAssert.Expect(LogType.Error, new Regex(@"could not save 'gameSettings\.json'"));

        using (temp == "locked" ? new FileStream(TempPath, FileMode.Open, FileAccess.Read, FileShare.None) : null)
            Assert.AreEqual(8f, LoadedJoystickSpeed(), "The default");

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(DamagedSave(state), File.ReadAllText(CorruptPath));
    }

    [Test]
    public void RecoveredTempFile_IsRepairedLikeANormalLoad([Values("missing field", "invalid value")] string fault)
    {
        string bad = fault == "missing field" ? "{\"joystickType\":1}" : "{\"joystickType\":1,\"JoystickSpeed\":-1,\"WorldScale\":99}";
        File.WriteAllText(SettingsPath, "");
        File.WriteAllText(TempPath, bad);
        ExpectOneWarning("recovered");
        if (fault == "invalid value")
        {
            ExpectOneWarning("'WorldScale'");
            ExpectOneWarning("'JoystickSpeed'");
        }

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(SettingsPath);

        Assert.AreEqual(JoystickType.Floating, loaded.joystickType);
        Assert.AreEqual(8f, loaded.JoystickSpeed);
        Assert.AreEqual(fault == "missing field" ? 1f : 3f, loaded.WorldScale);
        LogAssert.NoUnexpectedReceived();
    }

    // The temp file is then the only good copy, so not even a repair may write over it
    [Test]
    public void RecoveredSaveThatCannotBePutBack_StaysInTheTempFile()
    {
        const string invalid = "{\"JoystickSpeed\":-1,\"WorldScale\":2}";
        File.WriteAllText(SettingsPath, "");
        File.WriteAllText(TempPath, invalid);
        ExpectOneWarning("recovered.*[Cc]ould not put it back");
        ExpectOneWarning("'JoystickSpeed'");

        // The save can be read but not written
        using (new FileStream(SettingsPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            Assert.AreEqual(2f, SaveManager.LoadFile<GameSettings>(SettingsPath).WorldScale);

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(invalid, File.ReadAllText(TempPath));
    }

    // A read-only file refuses the copy with UnauthorizedAccessException, an open one with IOException
    [Test]
    public void DamagedReadOnlySave_IsStillRecoveredFromTheTempFile()
    {
        File.WriteAllText(SettingsPath, "");
        File.WriteAllText(TempPath, SettingsJson(12));
        File.SetAttributes(SettingsPath, FileAttributes.ReadOnly);
        ExpectOneWarning("recovered.*[Cc]ould not put it back");
        try
        {
            Assert.AreEqual(12f, LoadedJoystickSpeed());
        }
        finally
        {
            // The .corrupt copy takes over the attribute, and the teardown deletes both
            foreach (string file in Directory.GetFiles(dir))
                File.SetAttributes(file, FileAttributes.Normal);
        }

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(SettingsJson(12), File.ReadAllText(TempPath), "The only good copy");
    }

    [Test]
    public void RecoveredProgressWithAMissingUpgrade_IsRepairedAndSaved()
    {
        string path = Path.Combine(dir, "progress.json");
        var upgrades = new PlayerStats();
        upgrades.upgradableStats.Find(s => s.Name == "Strength").Value = 3;
        upgrades.upgradableStats.RemoveAll(s => s.Name == "Defense");
        File.WriteAllText(path + ".tmp", JsonUtility.ToJson(new Progress { gameStats = { TotalCoins = 500 }, playerStats = upgrades }));
        LogAssert.Expect(LogType.Warning, new Regex(@"progress\.json.*recovered"));
        LogAssert.Expect(LogType.Warning, new Regex(@"progress\.json.*Defense"));

        Progress loaded = SaveManager.LoadFile<Progress>(path);

        Assert.AreEqual(500f, loaded.gameStats.TotalCoins);
        Assert.AreEqual(3f, loaded.playerStats.GetStatValue("Strength"));
        Assert.AreEqual(1f, loaded.playerStats.GetStatValue("Defense"));
        LogAssert.NoUnexpectedReceived();
        Progress onDisk = JsonUtility.FromJson<Progress>(File.ReadAllText(path));
        Assert.AreEqual(500f, onDisk.gameStats.TotalCoins);
        Assert.IsTrue(onDisk.playerStats.upgradableStats.Exists(s => s.Name == "Defense"), "The repair is saved too");
    }
}
