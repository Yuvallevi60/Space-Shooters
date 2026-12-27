using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameSettings : IRepairableSave
{
    public JoystickType joystickType;
    public float JoystickSpeed; 
    public float SpawnInterval;
    public float WorldScale;

    // The Settings slider ranges. A loaded value outside them is clamped by Repair.
    public const float JoystickSpeedMin = 5, JoystickSpeedMax = 20;
    public const float SpawnIntervalMin = 0.1f, SpawnIntervalMax = 5;
    public const float WorldScaleMin = 1, WorldScaleMax = 3;

    public GameSettings()
    {
        joystickType = JoystickType.Dynamic;

        JoystickSpeed = 8;

        SpawnInterval = 3;

        WorldScale = 1;
    }

    // Rounds a spawn interval to the closest 0.1, the step of its Settings slider
    public static float RoundSpawnInterval(float spawnInterval) => (float)Math.Round(spawnInterval, 1);

    // Fixes SpawnInterval, WorldScale and JoystickSpeed so the game uses what Settings shows:
    // a value not above 0 (a 0 makes the game unplayable) is reset to its default, any other value
    // is clamped to its Settings range, and SpawnInterval is rounded to 0.1. Returns the fields it changed.
    public List<string> Repair()
    {
        var repaired = new List<string>();
        var defaults = new GameSettings();
        SpawnInterval = Fix(nameof(SpawnInterval), SpawnInterval, defaults.SpawnInterval, SpawnIntervalMin, SpawnIntervalMax, repaired, true);
        WorldScale = Fix(nameof(WorldScale), WorldScale, defaults.WorldScale, WorldScaleMin, WorldScaleMax, repaired, false);
        JoystickSpeed = Fix(nameof(JoystickSpeed), JoystickSpeed, defaults.JoystickSpeed, JoystickSpeedMin, JoystickSpeedMax, repaired, false);
        return repaired;
    }

    private static float Fix(string field, float value, float defaultValue, float min, float max, List<string> repaired, bool roundToATenth)
    {
        // Written as a negation so NaN counts as invalid. Mathf.Clamp takes +Infinity to max.
        float valid = !(value > 0) ? defaultValue : Mathf.Clamp(value, min, max);
        if (roundToATenth)
            valid = RoundSpawnInterval(valid);
        // NaN never equals itself, so a NaN value is always reported
        if (valid != value)
            repaired.Add(field);
        return valid;
    }

    public override string ToString()
    {
        string str = string.Empty;

        str += "joystickType: " + joystickType.ToString() + "\t";
        str += "JoystickSpeed: " + JoystickSpeed.ToString() + "\t";
        str += "SpawnInterval: " + SpawnInterval.ToString() + "\t";
        str += "WorldScale: " + WorldScale.ToString();

        return str;
    }
}
