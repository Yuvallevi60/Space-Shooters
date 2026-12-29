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

    private static string SettingsJson(float spawnInterval) => JsonUtility.ToJson(new GameSettings { SpawnInterval = spawnInterval });
    private static readonly string CutOffJson = SettingsJson(4).Substring(0, 30);

    private float LoadedSpawnInterval() => SaveManager.LoadFile<GameSettings>(SettingsPath).SpawnInterval;

    private static void ExpectOneWarning(string pattern) =>
        LogAssert.Expect(LogType.Warning, new Regex(@"gameSettings\.json.*" + pattern));

    private static string DamagedSave(string state) => state == "empty" ? "" : CutOffJson;

    [Test]
    public void MissingOrDamagedSave_IsRecoveredFromTheTempFile([Values("missing", "empty", "cut off")] string state)
    {
        if (state != "missing")
            File.WriteAllText(SettingsPath, DamagedSave(state));
        File.WriteAllText(TempPath, SettingsJson(2.5f));
        ExpectOneWarning(@"recovered.*gameSettings\.json\.tmp");

        Assert.AreEqual(2.5f, LoadedSpawnInterval());
        Assert.AreEqual(2.5f, LoadedSpawnInterval(), "The second load");

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(SettingsJson(2.5f), File.ReadAllText(SettingsPath));
        Assert.AreEqual(SettingsJson(2.5f), File.ReadAllText(TempPath), "The temp file stays until the next save");
        if (state == "missing")
            Assert.IsFalse(File.Exists(CorruptPath));
        else
            Assert.AreEqual(DamagedSave(state), File.ReadAllText(CorruptPath));
    }

    [Test]
    public void ValidSave_IgnoresTheTempFile()
    {
        File.WriteAllText(SettingsPath, SettingsJson(4));
        File.WriteAllText(TempPath, SettingsJson(2.5f));

        Assert.AreEqual(4f, LoadedSpawnInterval());

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(SettingsJson(4), File.ReadAllText(SettingsPath));
    }

    [Test]
    public void SaveThatCannotBeRead_IgnoresTheTempFile()
    {
        File.WriteAllText(SettingsPath, SettingsJson(4));
        File.WriteAllText(TempPath, SettingsJson(2.5f));
        LogAssert.Expect(LogType.Error, new Regex(@"could not read 'gameSettings\.json'"));

        using (new FileStream(SettingsPath, FileMode.Open, FileAccess.Read, FileShare.None))
            Assert.AreEqual(3f, LoadedSpawnInterval(), "The default");

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(SettingsJson(4), File.ReadAllText(SettingsPath));
    }

    [Test]
    public void DamagedSaveWithoutAGoodTempFile_IsCopiedAsideAndReset(
        [Values("empty", "cut off")] string state,
        [Values("missing", "empty", "cut off", "locked")] string temp)
    {
        File.WriteAllText(SettingsPath, DamagedSave(state));
        if (temp != "missing")
            File.WriteAllText(TempPath, temp == "locked" ? SettingsJson(2.5f) : DamagedSave(temp));
        ExpectOneWarning("reset to defaults");
        // A locked temp file also makes the save of the defaults fail
        if (temp == "locked")
            LogAssert.Expect(LogType.Error, new Regex(@"could not save 'gameSettings\.json'"));

        using (temp == "locked" ? new FileStream(TempPath, FileMode.Open, FileAccess.Read, FileShare.None) : null)
            Assert.AreEqual(3f, LoadedSpawnInterval(), "The default");

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(DamagedSave(state), File.ReadAllText(CorruptPath));
    }

    [Test]
    public void RecoveredTempFile_IsRepairedLikeANormalLoad([Values("missing field", "invalid value")] string fault)
    {
        string bad = fault == "missing field" ? "{\"SpawnInterval\":2.5}" : "{\"JoystickSpeed\":-1,\"SpawnInterval\":2.5,\"WorldScale\":99}";
        File.WriteAllText(SettingsPath, "");
        File.WriteAllText(TempPath, bad);
        ExpectOneWarning("recovered");
        if (fault == "invalid value")
        {
            ExpectOneWarning("'WorldScale'");
            ExpectOneWarning("'JoystickSpeed'");
        }

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(SettingsPath);

        Assert.AreEqual(2.5f, loaded.SpawnInterval);
        Assert.AreEqual(8f, loaded.JoystickSpeed);
        Assert.AreEqual(fault == "missing field" ? 1f : 3f, loaded.WorldScale);
        LogAssert.NoUnexpectedReceived();
    }

    // The temp file is then the only good copy, so not even a repair may write over it
    [Test]
    public void RecoveredSaveThatCannotBePutBack_StaysInTheTempFile()
    {
        const string invalid = "{\"JoystickSpeed\":-1,\"SpawnInterval\":2.5}";
        File.WriteAllText(SettingsPath, "");
        File.WriteAllText(TempPath, invalid);
        ExpectOneWarning("recovered.*[Cc]ould not put it back");
        ExpectOneWarning("'JoystickSpeed'");

        // The save can be read but not written
        using (new FileStream(SettingsPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            Assert.AreEqual(2.5f, LoadedSpawnInterval());

        LogAssert.NoUnexpectedReceived();
        Assert.AreEqual(invalid, File.ReadAllText(TempPath));
    }
}
