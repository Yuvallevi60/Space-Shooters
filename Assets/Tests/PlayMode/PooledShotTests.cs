// The tests load their prefabs through AssetDatabase, so they exist only in the Editor
#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

// A shot reused from the pool must work like a new one: visible, no old trail, and it hits again (#48, #50)
[Category("combat")][Category("player")]
public class PooledShotTests : PlaySceneTest
{
    private const string PlayerShotPath = "Assets/Prefabs/Shots/Laser Shot.prefab";
    private const string EnemyShotPath = "Assets/Prefabs/Shots/Enemy Laser Shot.prefab";
    private const string ChickenPath = "Assets/Prefabs/Enemies/Chicken.prefab";

    private const float EnemyShotSpeed = 5f;

    // The shot lives 5 seconds, so a return well before that comes from the hit, not from the lifetime
    private const float HitReturnTimeout = 2f;

    // Strength 5 in the shot prefab, times the saved stat of 3
    private const float PlayerShotStrength = 15f;

    // A shot that hit keeps flying for a second: from here it stays inside the boundaries
    private static readonly Vector2 EnemyPosition = Vector2.zero;

    // Far from each other and from the player
    private static readonly Vector2 FirstPosition = new(-5, 0);
    private static readonly Vector2 SecondPosition = new(5, 0);

    [UnityTest]
    public IEnumerator PlayerShot_AfterHittingAnEnemy_IsHiddenAndWorksAgainWhenReused()
    {
        yield return StartGameWithoutEnemies();
        GameObject prefab = LoadPrefab(PlayerShotPath);

        GameObject shot = HitNewEnemy(prefab);
        yield return WaitFor(() => EnemiesKilled == 1, "The first shot did not hit");

        Assert.IsTrue(shot.activeSelf, "The shot waits before it returns to the pool");
        yield return WaitFor(() =>
        {
            if (shot.activeSelf)
                AssertPartsEnabled(shot, false);
            return !shot.activeSelf;
        }, "The shot did not return to the pool");
        Assert.AreEqual(PlayerShotStrength, shot.GetComponent<ShotController>().Strength, "Strength in the first life");

        GameObject reused = HitNewEnemy(prefab);
        Assert.AreSame(shot, reused, "The pool must return the same shot");
        AssertPartsEnabled(reused, true);

        yield return WaitFor(() => EnemiesKilled == 2, "The reused shot did not hit");
        Assert.AreEqual(PlayerShotStrength, reused.GetComponent<ShotController>().Strength, "Strength in the second life");
    }

    [UnityTest]
    public IEnumerator EnemyShot_AfterHittingThePlayer_HitsAgainWhenReused()
    {
        yield return StartGameWithoutEnemies();
        GameObject prefab = LoadPrefab(EnemyShotPath);
        Player.Instance.CancelInvoke(); // No auto heal between the hits
        // The only active one; the shield's bar is off
        HealthBar healthBar = Object.FindFirstObjectByType<HealthBar>();
        float fullHealth = healthBar.slider.value;

        GameObject shot = SpawnEnemyShot(prefab, Player.Instance.transform.position);
        yield return WaitForReturn(shot, "The shot did not return to the pool at the hit");
        float healthAfterFirstHit = healthBar.slider.value;
        Assert.Less(healthAfterFirstHit, fullHealth, "The first shot did not hit");

        GameObject reused = SpawnEnemyShot(prefab, Player.Instance.transform.position);
        Assert.AreSame(shot, reused, "The pool must return the same shot");
        yield return WaitForReturn(reused, "The reused shot did not return to the pool at the hit");
        Assert.Less(healthBar.slider.value, healthAfterFirstHit, "The reused shot did not hit");
    }

    [UnityTest]
    public IEnumerator PlayerShot_ReusedInMidFlight_HasNoOldTrail()
    {
        yield return StartGameWithoutEnemies();
        GameObject prefab = LoadPrefab(PlayerShotPath);

        yield return AssertNoOldTrail(position => PoolManager.Spawn(prefab, position, Quaternion.identity));
    }

    [UnityTest]
    public IEnumerator EnemyShot_ReusedInMidFlight_HasNoOldTrail()
    {
        yield return StartGameWithoutEnemies();
        GameObject prefab = LoadPrefab(EnemyShotPath);

        yield return AssertNoOldTrail(position => SpawnEnemyShot(prefab, position));
    }

    private IEnumerator StartGameWithoutEnemies()
    {
        WriteSave("progress.json",
            "{\"playerStats\":{\"upgradableStats\":[{\"Name\":\"Strength\",\"Value\":3,\"MinValue\":1,\"MaxValue\":5}]}}");
        CreateManagers();
        yield return StartGame();

        // Random enemies would get in the way, and owls fire from the same pool
        Object.FindFirstObjectByType<SpawnManager>().CancelInvoke();
        foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            Object.Destroy(enemy.gameObject);
        yield return null;
    }

    private static IEnumerator WaitForReturn(GameObject shot, string failure)
    {
        float deadline = Time.realtimeSinceStartup + HitReturnTimeout;
        while (shot.activeSelf)
        {
            Assert.Less(Time.realtimeSinceStartup, deadline, failure);
            yield return null;
        }
    }

    private static int EnemiesKilled => GameManager.Instance.currentPlayStats.EnemiesKilled;

    private static GameObject LoadPrefab(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);

    // The shot starts on its target, so a slow frame cannot carry it past; the hit is still a real collision
    private static GameObject HitNewEnemy(GameObject shotPrefab)
    {
        GameObject chicken = Object.Instantiate(LoadPrefab(ChickenPath), EnemyPosition, Quaternion.identity);
        // It must not fly down into the player: that also counts as a kill
        chicken.GetComponent<MoveDown>().enabled = false;
        return PoolManager.Spawn(shotPrefab, EnemyPosition, Quaternion.identity);
    }

    // Fires straight up, as EnemyShooting does with its own target
    private static GameObject SpawnEnemyShot(GameObject prefab, Vector2 position)
    {
        GameObject shot = PoolManager.Spawn(prefab, position, Quaternion.identity);
        shot.GetComponent<EnemyShotController>().Initialize(position + Vector2.up, EnemyShotSpeed);
        return shot;
    }

    private static void AssertPartsEnabled(GameObject shot, bool expected)
    {
        Assert.AreEqual(expected, shot.GetComponent<Collider2D>().enabled, "Collider enabled");
        Assert.AreEqual(expected, shot.GetComponent<SpriteRenderer>().enabled, "Sprite enabled");
        Assert.AreEqual(expected, shot.GetComponent<TrailRenderer>().enabled, "Trail enabled");
    }

    private static IEnumerator AssertNoOldTrail(System.Func<Vector2, GameObject> spawn)
    {
        GameObject shot = spawn(FirstPosition);
        TrailRenderer trail = shot.GetComponent<TrailRenderer>();
        yield return WaitFor(() => trail.positionCount > 0, "The flying shot has no trail");

        // Same frame, so the old points did not have the time to fade
        PooledObject.Despawn(shot);
        GameObject reused = spawn(SecondPosition);
        Assert.AreSame(shot, reused, "The pool must return the same shot");

        AssertTrailIsOnTheRight(trail);
        yield return WaitFor(() => trail.positionCount > 0, "The reused shot has no trail");
        AssertTrailIsOnTheRight(trail);
    }

    // The first life was on the left side of the screen, the second one is on the right
    private static void AssertTrailIsOnTheRight(TrailRenderer trail)
    {
        for (int i = 0; i < trail.positionCount; i++)
            Assert.Greater(trail.GetPosition(i).x, 0f, "Trail point from the previous life");
    }
}
#endif
