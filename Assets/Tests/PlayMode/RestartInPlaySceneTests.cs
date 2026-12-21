using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

// Restart after a Game Over starts exactly one clean game, also when the dead player is hit again (#38, #39)
[Category("flow")][Category("menus")][Category("player")][Category("combat")]
public class RestartInPlaySceneTests : PlaySceneTest
{
    private const float DeadlyDamage = 1000f;

    // An error or exception logged during the test also fails it (Unity Test Framework)
    [UnityTest]
    public IEnumerator Restart_DeadPlayerHitInTheSameFrame_OneCleanGameStarts()
    {
        CreateManagers();
        yield return StartGame();

        // Score and a kill from a real enemy, coins as a picked up Coin gives them
        yield return WaitFor(() => Object.FindFirstObjectByType<Enemy>() != null, "No enemy spawned");
        Object.FindFirstObjectByType<Enemy>().TakeDamage(DeadlyDamage);
        EventManager.Instance.MoneyChanged(7);
        CurrentPlayStats oldGame = GameManager.Instance.currentPlayStats;
        Assert.Greater(oldGame.Score, 0);
        Assert.Greater(oldGame.Coins, 0);
        Assert.Greater(oldGame.EnemiesKilled, 0);

        Player oldPlayer = Player.Instance;
        oldPlayer.TakeDamage(DeadlyDamage);
        Assert.AreEqual(GameState.GameOver, GameManager.Instance.State);

        // Only the open Game Over menu has an active Restart button
        GameObject.Find("Restart").GetComponent<Button>().onClick.Invoke();
        oldPlayer.TakeDamage(DeadlyDamage);

        // The saves started empty, so the game that ended is the first one
        Assert.AreEqual(1, GameManager.Instance.gameStats.GamesPlayed, "GamesPlayed before the reload");

        yield return WaitFor(() => Player.Instance != null && Player.Instance != oldPlayer, "PlayScene did not reload");

        Assert.AreEqual(1, GameManager.Instance.gameStats.GamesPlayed, "GamesPlayed after the reload");
        Assert.AreEqual(GameState.Playing, GameManager.Instance.State);
        Assert.AreEqual(1f, Time.timeScale);
        CurrentPlayStats newGame = GameManager.Instance.currentPlayStats;
        Assert.AreEqual(0, newGame.Score);
        Assert.AreEqual(0, newGame.Coins);
        Assert.AreEqual(0, newGame.EnemiesKilled);
    }
}
