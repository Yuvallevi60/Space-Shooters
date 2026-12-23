using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

[Category("saves")]
public class GameStatsRangeTests
{
    private string dir;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "GameStatsRangeTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(dir, true);
    }

    // The game only adds coins it collected and never spends more than it has, so a negative
    // coin count can only come from a damaged or edited file. The other save types repair that on load.
    [Test]
    public void GameStats_NegativeTotalCoins_IsNotLoadedAsItIs()
    {
        string path = Path.Combine(dir, "gameStats.json");
        File.WriteAllText(path, JsonUtility.ToJson(new GameStats { GamesPlayed = 4, TotalCoins = -500 }));

        GameStats loaded = SaveManager.LoadFile<GameStats>(path);

        Assert.GreaterOrEqual(loaded.TotalCoins, 0f, "TotalCoins after loading a gameStats.json with TotalCoins -500");
    }
}
