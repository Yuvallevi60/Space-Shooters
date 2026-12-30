using System;
using System.Collections.Generic;

// Everything the player earns, in one save file: the coins and the upgrades are written
// together or not at all. The field names are the keys in the file.
[Serializable]
public class Progress : IRepairableSave
{
    public GameStats gameStats = new GameStats();
    public PlayerStats playerStats = new PlayerStats();

    public List<string> Repair() => playerStats.Repair();
}
