using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A playerStats.json that parses but holds bad values must be repaired in full, not only in the
// first entry of each known stat.
[Category("saves")]
public class PlayerStatsLeftoverTests
{
    private string dir;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "PlayerStatsLeftoverTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(dir, true);
    }

    [Test]
    public void PlayerStats_ExtraEntriesAndBadPlainFields_AreRepairedOnLoad()
    {
        var saved = new PlayerStats { MagnetDuration = 0, ShieldHealth = 0, HeartHealVal = -2, CoinMaxValue = -5 };
        saved.upgradableStats.Add(new UpgradableStat(StatNames.Defense, 1, 5));
        saved.upgradableStats.Add(new UpgradableStat("Luck", 1, 5));
        string path = Path.Combine(dir, "playerStats.json");
        File.WriteAllText(path, JsonUtility.ToJson(saved));

        PlayerStats loaded = SaveManager.LoadFile<PlayerStats>(path);

        var wrong = new List<string>();
        string[] known = { StatNames.Strength, StatNames.Defense, StatNames.MaxHealth, StatNames.HealRate };
        string[] names = loaded.upgradableStats.Select(s => s.Name).ToArray();
        if (!names.OrderBy(n => n).SequenceEqual(known.OrderBy(n => n)))
            wrong.Add("upgradableStats: " + string.Join(", ", names));
        if (!(loaded.MagnetDuration > 0))
            wrong.Add("MagnetDuration: " + loaded.MagnetDuration);
        if (!(loaded.ShieldHealth > 0))
            wrong.Add("ShieldHealth: " + loaded.ShieldHealth);
        if (!(loaded.HeartHealVal > 0))
            wrong.Add("HeartHealVal: " + loaded.HeartHealVal);
        if (loaded.CoinMinValue < 0 || loaded.CoinMaxValue < loaded.CoinMinValue)
            wrong.Add($"coin value: {loaded.CoinMinValue} to {loaded.CoinMaxValue}");

        Assert.IsEmpty(wrong, "Bad values still in use after the load: " + string.Join(" | ", wrong));
    }
}
