using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class PlayerStats : IRepairableSave
{
    public List<UpgradableStat> upgradableStats;

    public float AutoHealPrecent;

    public float HeartHealVal;
    public float MagnetDuration;
    public float ShieldHealth;

    public int CoinMinValue;
    public int CoinMaxValue;


    public PlayerStats()
    {
        InitializeUpgradableStats();

        MagnetDuration = 15;

        HeartHealVal = 2;
        AutoHealPrecent = 1;

        ShieldHealth = 2;

        CoinMinValue = 1;
        CoinMaxValue = 5;
    }

    private void InitializeUpgradableStats()
    {
        upgradableStats = new List<UpgradableStat>
        {
            new ("Strength", 1, 5),
            new ("Defense", 1, 5),
            new ("MaxHealth", 10, 20),
            new ("HealRate", 1, 5)
        };
    }

    // Adds missing upgradable stats and resets any whose Value is outside its range,
    // using the defaults from InitializeUpgradableStats. Other saved values are kept.
    public List<string> Repair()
    {
        var repaired = new List<string>();
        upgradableStats ??= new List<UpgradableStat>();

        foreach (UpgradableStat defaultStat in new PlayerStats().upgradableStats)
        {
            int index = upgradableStats.FindIndex(s => s != null && s.Name == defaultStat.Name);
            if (index < 0)
            {
                upgradableStats.Add(defaultStat);
                repaired.Add(defaultStat.Name);
            }
            else
            {
                UpgradableStat stat = upgradableStats[index];
                // Written as a negation so NaN counts as invalid. Min/Max never change in play,
                // so the whole stat goes back to its default and stays valid on the next load.
                if (!(stat.Value >= stat.MinValue && stat.Value <= stat.MaxValue))
                {
                    upgradableStats[index] = defaultStat;
                    repaired.Add(defaultStat.Name);
                }
            }
        }
        return repaired;
    }

    public UpgradableStat GetStat(string name)
    {
        var stat = upgradableStats.FirstOrDefault(s => s.Name == name);
        if (stat != null)
            return stat;
        else
            throw new ArgumentException($"Stat with name {name} not found.");
    }

    public float GetStatValue(string name)
    {
        var stat = upgradableStats.FirstOrDefault(s => s.Name == name);
        if (stat != null)
            return stat.Value;
        else
            throw new ArgumentException($"Stat with name {name} not found.");
    }


    public bool UpgradeStat(string name, float value)
    {
        var stat = upgradableStats.FirstOrDefault(s => s.Name == name);
        if (stat != null)
            return stat.Upgrade(value);
        else
            throw new ArgumentException($"Stat with name {name} not found.");
    }
}

