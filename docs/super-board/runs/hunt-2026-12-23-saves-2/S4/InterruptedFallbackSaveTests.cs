using System;
using System.IO;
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
}
