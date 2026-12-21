using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

// Between Restart (or Play) and the new PlayScene's load, the old scene must not end, count or score a game (#38).
// EditMode cannot load a scene: the tests record the load request and call SceneLoaded themselves.
[Category("flow")]
public class RestartTests
{
    private string dir;
    private GameObject managers;
    private GameManager gameManager;
    private float timeScale;
    private List<int> loads;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "RestartTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        SaveManager.SaveFolder = dir;
        timeScale = Time.timeScale;

        // EditMode runs no Awake, so wire the singletons by hand; GameManager.Awake would load real saves.
        managers = new GameObject("Managers");
        EventManager.Instance = managers.AddComponent<EventManager>();
        SetPrivate(typeof(SaveManager), "Instance", null, managers.AddComponent<SaveManager>());
        gameManager = managers.AddComponent<GameManager>();
        GameManager.Instance = gameManager;
        gameManager.gameStats = new GameStats();
        gameManager.currentPlayStats = new CurrentPlayStats { Score = 10, Coins = 7, EnemiesKilled = 3 };

        loads = new List<int>();
        gameManager.loadScene = index => loads.Add(index);
    }

    [TearDown]
    public void TearDown()
    {
        GameManager.Instance = null;
        EventManager.Instance = null;
        SetPrivate(typeof(SaveManager), "Instance", null, null);
        UnityEngine.Object.DestroyImmediate(managers);
        Time.timeScale = timeScale;
        SaveManager.SaveFolder = null;
        Directory.Delete(dir, true);
    }

    private static void SetPrivate(Type type, string property, object target, object value)
    {
        type.GetProperty(property).SetValue(target, value);
    }

    // A game that just ended: the Game Over screen is up and the game was counted once
    private void EndGame()
    {
        SetPrivate(typeof(GameManager), "State", gameManager, GameState.Playing);
        gameManager.GameOver();
    }

    private void ShowMainMenu()
    {
        SetPrivate(typeof(GameManager), "State", gameManager, GameState.Menu);
        Time.timeScale = 1;
    }

    [Test]
    public void Restart_BeforeTheLoad_TheOldGameStaysOverAndCannotEndAgain()
    {
        EndGame();
        int gamesPlayed = gameManager.gameStats.GamesPlayed;
        float totalCoins = gameManager.gameStats.TotalCoins;

        gameManager.StartGame();

        Assert.AreEqual(GameState.GameOver, gameManager.State);
        Assert.AreEqual(0f, Time.timeScale);

        // A hit on the dead player in the old scene
        gameManager.GameOver();

        Assert.AreEqual(GameState.GameOver, gameManager.State);
        Assert.AreEqual(0f, Time.timeScale);
        Assert.AreEqual(gamesPlayed, gameManager.gameStats.GamesPlayed);
        Assert.AreEqual(totalCoins, gameManager.gameStats.TotalCoins);
    }

    [Test]
    public void Restart_ScoreAndCoinsBeforeTheLoad_AreNotInTheNewGame()
    {
        EndGame();

        gameManager.StartGame();
        // What UIManager.AddScore / AddMoney do for an enemy or a coin in the old scene
        gameManager.currentPlayStats.Score += 5;
        gameManager.currentPlayStats.Coins += 3;
        gameManager.currentPlayStats.EnemiesKilled++;
        gameManager.SceneLoaded(1);

        Assert.AreEqual(0, gameManager.currentPlayStats.Score);
        Assert.AreEqual(0, gameManager.currentPlayStats.Coins);
        Assert.AreEqual(0, gameManager.currentPlayStats.EnemiesKilled);
    }

    [Test]
    public void Restart_WhenPlaySceneHasLoaded_ANewGameIsRunning()
    {
        EndGame();

        gameManager.StartGame();
        gameManager.SceneLoaded(1);

        AssertNewGameRunning();
    }

    [Test]
    public void Play_WhenPlaySceneHasLoaded_ANewGameIsRunning()
    {
        ShowMainMenu();

        gameManager.StartGame();
        gameManager.SceneLoaded(1);

        AssertNewGameRunning();
    }

    [Test]
    public void Restart_SecondPressBeforeTheLoad_StartsNoSecondLoad()
    {
        EndGame();

        gameManager.StartGame();
        gameManager.StartGame();

        Assert.AreEqual(new List<int> { 1 }, loads);
    }

    [Test]
    public void Play_SecondPressBeforeTheLoad_StartsNoSecondLoad()
    {
        ShowMainMenu();

        gameManager.StartGame();
        gameManager.StartGame();

        Assert.AreEqual(new List<int> { 1 }, loads);
    }

    [Test]
    public void Restart_ReturnToMenuBeforeTheLoad_ChangesNothing()
    {
        EndGame();

        gameManager.StartGame();
        gameManager.ReturnToMenu();

        AssertOldGameStillOver();
        Assert.AreEqual(new List<int> { 1 }, loads);
    }

    // sceneLoaded also fires for a PlayScene that StartGame did not ask for (Play pressed in the Editor)
    [Test]
    public void PlaySceneLoaded_WithoutStartGame_ChangesNothing()
    {
        EndGame();

        gameManager.SceneLoaded(1);

        AssertOldGameStillOver();
        Assert.IsEmpty(loads);
    }

    [Test]
    public void Restart_AnotherSceneLoadsFirst_TheNewGameStillWaitsForPlayScene()
    {
        EndGame();

        gameManager.StartGame();
        gameManager.SceneLoaded(0);

        AssertOldGameStillOver();

        gameManager.SceneLoaded(1);

        AssertNewGameRunning();
    }

    // The score, coins and kills are the ones SetUp gave the old game
    private void AssertOldGameStillOver()
    {
        Assert.AreEqual(GameState.GameOver, gameManager.State);
        Assert.AreEqual(0f, Time.timeScale);
        Assert.AreEqual(10, gameManager.currentPlayStats.Score);
        Assert.AreEqual(7, gameManager.currentPlayStats.Coins);
        Assert.AreEqual(3, gameManager.currentPlayStats.EnemiesKilled);
    }

    private void AssertNewGameRunning()
    {
        Assert.AreEqual(new List<int> { 1 }, loads);
        Assert.AreEqual(GameState.Playing, gameManager.State);
        Assert.AreEqual(1f, Time.timeScale);
        Assert.AreEqual(0, gameManager.currentPlayStats.Score);
        Assert.AreEqual(0, gameManager.currentPlayStats.Coins);
        Assert.AreEqual(0, gameManager.currentPlayStats.EnemiesKilled);
    }
}
