// The test loads its prefabs through AssetDatabase, so it exists only in the Editor
#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

// What the Game Over screen shows is what was saved, also when more hits and pickups
// arrive in the physics step that killed the player
[Category("menus")][Category("flow")]
public class SameStepGameOverTests : PlaySceneTest
{
    private const string CoinPath = "Assets/Prefabs/Drops/Coin.prefab";
    private const string ChickenPath = "Assets/Prefabs/Enemies/Chicken.prefab";

    // Longer than the HUD counters take to roll to their final value
    private const float HudSettleTime = 1.5f;

    [UnityTest]
    public IEnumerator GameOver_EnemiesAndCoinsTouchThePlayerInTheDeadlyStep_ShownTotalsAreSaved()
    {
        CreateManagers();
        yield return StartGame();

        // Random enemies would get in the way
        Object.FindFirstObjectByType<SpawnManager>().CancelInvoke();
        foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            Object.Destroy(enemy.gameObject);
        yield return null;

        // One health point left, so the first enemy that touches the player ends the game
        Player player = Player.Instance;
        player.CancelInvoke(); // No auto heal
        player.TakeDamage(Object.FindFirstObjectByType<HealthBar>().slider.value - 1);
        Assert.AreEqual(GameState.Playing, GameManager.Instance.State, "State before the deadly step");

        // All of them touch the player in the next physics step. The order of the callbacks is up to the
        // physics engine, but with two enemies one always comes after the deadly hit.
        Vector3 position = player.transform.position;
        Spawn(CoinPath, position);
        Spawn(ChickenPath, position);
        Spawn(ChickenPath, position);
        Spawn(CoinPath, position);

        yield return WaitFor(() => GameManager.Instance.State == GameState.GameOver, "The player did not die");
        yield return new WaitForSecondsRealtime(HudSettleTime);

        // The saves started empty, so the totals are those of this one game
        GameStats saved = SaveManager.Instance.LoadProgress().gameStats;
        string shownScore = GameObject.Find("Score Text").GetComponent<TextMeshProUGUI>().text;
        string shownCoins = GameObject.Find("Money Text").GetComponent<TextMeshProUGUI>().text;
        int kills = GameManager.Instance.currentPlayStats.EnemiesKilled;

        Assert.AreEqual(1, saved.GamesPlayed, "Saved games");
        Assert.AreEqual(
            $"score {shownScore}, coins {shownCoins}, kills {kills}",
            $"score {saved.RecordScore}, coins {saved.TotalCoins}, kills {saved.TotalEnemiesKilled}",
            "The Game Over screen (expected) against the save file (actual)");
    }

    private static void Spawn(string prefabPath, Vector3 position) =>
        Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath), position, Quaternion.identity);
}
#endif
