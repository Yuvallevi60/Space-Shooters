using System;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Saves that cannot be read at startup must not stop the game, and must survive the game that follows (#112)
[Category("saves")][Category("flow")]
public class UnreadableSaveInPlaySceneTests : PlaySceneTest
{
    private static readonly string[] Files = { "gameSettings.json", "gameStats.json", "playerStats.json" };

    [TearDown]
    public void RestoreReads() => SaveManager.readFile = File.ReadAllText;

    private static string TextOf(string file) => File.ReadAllText(Path.Combine(SaveManager.SaveFolder, file));

    // An error or exception that is not expected here also fails the test (Unity Test Framework)
    [UnityTest]
    public IEnumerator ReadsRefusedAtStartup_AGameRunsAndTheNextLaunchHasTheOldProgress()
    {
        var upgrades = new PlayerStats();
        upgrades.UpgradeStat("Strength", 2);
        WriteSave(Files[0], JsonUtility.ToJson(new GameSettings { SpawnRate = 2.5f }));
        WriteSave(Files[1], JsonUtility.ToJson(new GameStats { TotalCoins = 500, RecordScore = 90 }));
        WriteSave(Files[2], JsonUtility.ToJson(upgrades));
        string[] old = Array.ConvertAll(Files, TextOf);

        foreach (string file in Files)
            LogAssert.Expect(LogType.Error, new Regex($"SaveManager.*{Regex.Escape(file)}.*access denied"));
        SaveManager.readFile = _ => throw new UnauthorizedAccessException("access denied");
        CreateManagers();
        SaveManager.readFile = File.ReadAllText;

        yield return StartGame();
        Assert.AreEqual(GameState.Playing, GameManager.Instance.State);
        EventManager.Instance.MoneyChanged(7);
        Player.Instance.TakeDamage(1000f);

        Assert.AreEqual(GameState.GameOver, GameManager.Instance.State);
        Assert.AreEqual(7f, GameManager.Instance.gameStats.TotalCoins, "Setup: the game was played on defaults");
        CollectionAssert.AreEqual(old, Array.ConvertAll(Files, TextOf));

        CreateManagers(); // the next launch
        Assert.AreEqual(500f, GameManager.Instance.gameStats.TotalCoins);
        Assert.AreEqual(3f, GameManager.Instance.playerStats.GetStatValue("Strength"));
        Assert.AreEqual(2.5f, GameManager.Instance.gameSettings.SpawnRate);
    }
}
