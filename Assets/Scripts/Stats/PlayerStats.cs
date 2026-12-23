using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class PlayerStats : IRepairableSave
{
    public List<UpgradableStat> upgradableStats;

    public float AutoHealPercent;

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
        AutoHealPercent = 1;

        ShieldHealth = 2;

        CoinMinValue = 1;
        CoinMaxValue = 5;
    }

    private void InitializeUpgradableStats()
    {
        upgradableStats = new List<UpgradableStat>
        {
            new (StatNames.Strength, 1, 5),
            new (StatNames.Defense, 1, 5),
            new (StatNames.MaxHealth, 10, 20),
            new (StatNames.HealRate, 1, 5)
        };
    }

    // Adds missing upgradable stats. MinValue and MaxValue always come from the defaults in
    // InitializeUpgradableStats; a saved Value inside the default range is kept, any other Value
    // (NaN included) goes back to the default. Returns the names of the stats it changed.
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
                bool rangeChanged = stat.MinValue != defaultStat.MinValue || stat.MaxValue != defaultStat.MaxValue;
                // Written as a negation so NaN counts as invalid.
                bool valueValid = stat.Value >= defaultStat.MinValue && stat.Value <= defaultStat.MaxValue;
                if (rangeChanged || !valueValid)
                {
                    stat.MinValue = defaultStat.MinValue;
                    stat.MaxValue = defaultStat.MaxValue;
                    if (!valueValid)
                        stat.Value = defaultStat.Value;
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

