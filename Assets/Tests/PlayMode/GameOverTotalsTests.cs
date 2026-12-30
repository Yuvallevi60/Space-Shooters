// The test loads its prefabs through AssetDatabase, so it exists only in the Editor
#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

// The totals of a game are final when the player dies (#142)
[Category("flow")][Category("combat")]
public class GameOverTotalsTests : PlaySceneTest
{
    private const string ChickenPath = "Assets/Prefabs/Enemies/Chicken.prefab";

    [UnityTest]
    public IEnumerator AfterGameOver_ScoreMoneyAndEnemyDeath_LeaveTheTotalsUnchanged()
    {
        yield return StartQuietGame();

        EventManager.Instance.ScoreChanged(5);
        EventManager.Instance.MoneyChanged(3);
        GameManager.Instance.GameOver();

        EventManager.Instance.ScoreChanged(5);
        EventManager.Instance.MoneyChanged(3);
        SpawnChicken(Vector3.zero).TakeDamage(float.MaxValue);

        CurrentPlayStats stats = GameManager.Instance.currentPlayStats;
        Assert.AreEqual(
            "score 5, coins 3, kills 0",
            $"score {stats.Score}, coins {stats.Coins}, kills {stats.EnemiesKilled}");
    }

    [UnityTest]
    public IEnumerator EnemyThatKillsThePlayer_IsCountedInTheShownAndSavedTotals()
    {
        yield return StartQuietGame();

        // One health point left, so the first enemy that touches the player ends the game
        Player player = Player.Instance;
        player.CancelInvoke(); // No auto heal
        player.TakeDamage(Object.FindFirstObjectByType<HealthBar>().slider.value - 1);
        SpawnChicken(player.transform.position);

        yield return WaitFor(() => GameManager.Instance.State == GameState.GameOver, "The player did not die");

        CurrentPlayStats stats = GameManager.Instance.currentPlayStats;
        GameStats saved = SaveManager.Instance.LoadProgress().gameStats;
        Assert.AreEqual(1, stats.EnemiesKilled, "Shown kills");
        Assert.Greater(stats.Score, 0, "Shown score");
        Assert.AreEqual(stats.EnemiesKilled, saved.TotalEnemiesKilled, "Saved kills");
        Assert.AreEqual(stats.Score, saved.RecordScore, "Saved score");
    }

    // A game without random enemies, which would add to the totals
    private IEnumerator StartQuietGame()
    {
        CreateManagers();
        yield return StartGame();

        Object.FindFirstObjectByType<SpawnManager>().CancelInvoke();
        foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            Object.Destroy(enemy.gameObject);
        yield return null;
    }

    private static Enemy SpawnChicken(Vector3 position) =>
        Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(ChickenPath), position, Quaternion.identity)
            .GetComponent<Enemy>();
}
#endif
