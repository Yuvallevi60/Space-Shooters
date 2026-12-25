// The test loads the prefabs through AssetDatabase, so it exists only in the Editor
#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

// Every Defense level that the player buys lowers what at least one attack in the game takes from the player.
// The strengths come from the real prefabs and the damage from the real player's health bar.
[Category("upgrades")][Category("player")][Category("combat")]
public class DefenseUpgradeTests : PlaySceneTest
{
    private const float UpgradeValue = 1f; // One press in the Upgrades menu, as in MainMenu.unity
    private const float Tolerance = 1e-4f;

    [UnityTest]
    public IEnumerator EveryDefenseUpgrade_LowersTheDamageOfAtLeastOneAttack()
    {
        List<IDamageDealer> attackers = LoadAttackers();
        Assert.IsNotEmpty(attackers, "No attacker prefab was found");

        CreateManagers();
        yield return StartGame();
        float level = Player.Instance.Defense;
        float[] damage = TakeOneHitOfEach(attackers);
        var useless = new List<string>();

        while (GameManager.Instance.playerStats.UpgradeStat(StatNames.Defense, UpgradeValue))
        {
            yield return StartNextGame();
            float nextLevel = Player.Instance.Defense;
            float[] nextDamage = TakeOneHitOfEach(attackers);
            if (!nextDamage.Where((value, i) => value < damage[i] - Tolerance).Any())
                useless.Add($"{level} to {nextLevel}: {string.Join(", ", nextDamage)}");
            level = nextLevel;
            damage = nextDamage;
        }

        string names = string.Join(", ", attackers.Select(a => $"{((Component)a).name} (strength {a.Strength})"));
        Assert.IsEmpty(useless, $"Defense upgrades that lower no damage. Damage of {names}");
    }

    // Everything that can hit the player: the enemies and their shots, not the player's own shot
    private static List<IDamageDealer> LoadAttackers()
    {
        return AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" })
            .Select(guid => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)))
            .Select(prefab => prefab.GetComponent<IDamageDealer>())
            .Where(dealer => dealer != null && !(dealer is ShotController))
            .ToList();
    }

    // Player reads its upgrades when a game starts
    private IEnumerator StartNextGame()
    {
        Player oldPlayer = Player.Instance;
        GameManager.Instance.GameOver();
        GameManager.Instance.StartGame();
        yield return WaitFor(() => Player.Instance != null && Player.Instance != oldPlayer, "PlayScene did not reload");
        yield return null; // Player.Start
    }

    // All in one frame, so no auto heal and no other enemy comes between the readings
    private static float[] TakeOneHitOfEach(List<IDamageDealer> attackers)
    {
        // The only active one; the shield's bar is off
        HealthBar healthBar = Object.FindFirstObjectByType<HealthBar>();
        return attackers.Select(attacker =>
        {
            Player.Instance.UpdateHealth(healthBar.slider.maxValue); // Back to full health
            float before = healthBar.slider.value;
            DamageManager.Instance.Attack(attacker, Player.Instance);
            return before - healthBar.slider.value;
        }).ToArray();
    }
}
#endif
