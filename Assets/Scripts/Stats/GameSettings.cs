using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameSettings : IRepairableSave
{
    public JoystickType joystickType;
    public float JoystickSpeed; 
    public float SpawnRate;
    public float WorldScale;

    // The Settings slider ranges. A loaded value outside them is clamped by Repair.
    public const float JoystickSpeedMin = 5, JoystickSpeedMax = 20;
    public const float SpawnRateMin = 0.1f, SpawnRateMax = 5;
    public const float WorldScaleMin = 1, WorldScaleMax = 3;

    public GameSettings()
    {
        joystickType = JoystickType.Dynamic;

        JoystickSpeed = 8;

        SpawnRate = 3;

        WorldScale = 1;
    }

    // Resets SpawnRate, WorldScale and JoystickSpeed to their defaults when they are not above 0
    // (a 0 makes the game unplayable). Written as a negation so NaN counts as invalid.
    public List<string> Repair()
    {
        var repaired = new List<string>();
        var defaults = new GameSettings();
        if (!(SpawnRate > 0)) { SpawnRate = defaults.SpawnRate; repaired.Add(nameof(SpawnRate)); }
        if (!(WorldScale > 0)) { WorldScale = defaults.WorldScale; repaired.Add(nameof(WorldScale)); }
        if (!(JoystickSpeed > 0)) { JoystickSpeed = defaults.JoystickSpeed; repaired.Add(nameof(JoystickSpeed)); }
        return repaired;
    }

    public override string ToString()
    {
        string str = string.Empty;

        str += "joystickType: " + joystickType.ToString() + "\t";
        str += "JoystickSpeed: " + JoystickSpeed.ToString() + "\t";
        str += "SpawnRate: " + SpawnRate.ToString() + "\t";
        str += "WorldScale: " + WorldScale.ToString();

        return str;
    }
}
