using System.Collections;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// A progress.json with damaged upgrades must not stop a game from starting (#13, #18)
[Category("saves")][Category("player")]
public class DamagedSaveTests : PlaySceneTest
{
    public enum Damage { DefenseMissing, DefenseWithoutValues }

    private const string Strength = "{\"Name\":\"Strength\",\"Value\":3,\"MinValue\":1,\"MaxValue\":5}";
    private const string MaxHealth = "{\"Name\":\"MaxHealth\",\"Value\":10,\"MinValue\":10,\"MaxValue\":20}";
    private const string HealRate = "{\"Name\":\"HealRate\",\"Value\":1,\"MinValue\":1,\"MaxValue\":5}";

    // An error or exception logged during the test also fails it (Unity Test Framework)
    [UnityTest]
    public IEnumerator StartGame_WithDamagedPlayerStats_ANewGameIsRunning([Values] Damage damage)
    {
        // HealRate is left out with the second damage: JsonUtility fills an entry's missing fields
        // from the default list when both lists have the same length, which hides the damage.
        string stats = damage == Damage.DefenseMissing
            ? $"{Strength},{MaxHealth},{HealRate}"
            : $"{Strength},{{\"Name\":\"Defense\"}},{MaxHealth}";
        WriteSave("progress.json", $"{{\"playerStats\":{{\"upgradableStats\":[{stats}]}}}}");
        CreateManagers();

        yield return StartGame();

        Assert.AreEqual("PlayScene", SceneManager.GetActiveScene().name);
        Assert.AreEqual(GameState.Playing, GameManager.Instance.State);
        Assert.AreEqual(1f, Player.Instance.Defense);
        // Only the damaged file holds 3, so it is the one that was loaded
        Assert.AreEqual(3f, GameManager.Instance.playerStats.GetStatValue("Strength"));
    }
}
