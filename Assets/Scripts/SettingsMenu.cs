using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MenuHandler;

public class SettingsMenu : MonoBehaviour
{   
    [SerializeField] private TMP_Dropdown joystickType;

    [SerializeField] private Slider joystickSpeedSlider;
    [SerializeField] private TextMeshProUGUI _joystickSpeed;

    [SerializeField] private Slider spawnIntervalSlider;
    [SerializeField] private TextMeshProUGUI _spawnInterval;

    [SerializeField] private Slider worldScaleSlider;
    [SerializeField] private TextMeshProUGUI _worldScale;

    // The settings as last passed to a save, to tell whether anything changed since
    private string savedSettings;

    // True while a change made by a held slider waits for its release
    private bool savePending;

    private void Start()
    {      
        SetRangeWithoutNotify(joystickSpeedSlider, GameSettings.JoystickSpeedMin, GameSettings.JoystickSpeedMax);
        SetRangeWithoutNotify(spawnIntervalSlider, GameSettings.SpawnIntervalMin, GameSettings.SpawnIntervalMax);
        SetRangeWithoutNotify(worldScaleSlider, GameSettings.WorldScaleMin, GameSettings.WorldScaleMax);

        InitializedFields();

        foreach (SettingsSlider slider in SettingsSliders())
            slider.Released += SaveIfChanged;
    }

    private IEnumerable<SettingsSlider> SettingsSliders() =>
        new[] { joystickSpeedSlider, spawnIntervalSlider, worldScaleSlider }.OfType<SettingsSlider>();

    // The app can be closed while it is in the background, so a change that is not on the disk is saved on the way out.
    // This is here and not in SettingsSlider, where it would hide Selectable's own OnApplicationFocus.
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            SaveBeforeLeaving();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
            SaveBeforeLeaving();
    }

    // Ends the holds, which saves their pending change, and tries again a save that failed before.
    // The end of a hold already tries that again, so one call never tries twice for the same change.
    private void SaveBeforeLeaving()
    {
        bool wasHeld = SettingsSliders().Any(slider => slider.IsHeld);
        foreach (SettingsSlider slider in SettingsSliders())
            slider.EndHold();

        if (!wasHeld && GameManager.Instance != null && GameManager.Instance.SettingsSaveFailed)
            SaveIfChanged();
    }

    // The page can close during a drag (Android Back), and then the slider gets no release.
    // Closing it is also the last chance on this page to write settings whose save failed.
    // GameManager is already gone when Play Mode or a test ends with the page open.
    private void OnDisable()
    {
        if (GameManager.Instance != null && (savePending || GameManager.Instance.SettingsSaveFailed))
            SaveIfChanged();
    }

    // A slider clamps its value into a new range and calls its change handler when that moves it,
    // so widen the range, move the value into the final one without a call, then narrow the range.
    private static void SetRangeWithoutNotify(Slider slider, float min, float max)
    {
        slider.minValue = Mathf.Min(slider.minValue, min);
        slider.maxValue = Mathf.Max(slider.maxValue, max);
        slider.SetValueWithoutNotify(Mathf.Clamp(slider.value, min, max));
        slider.minValue = min;
        slider.maxValue = max;
    }


    // Shows the saved settings; the controls are set without notify, so nothing is saved
    private void InitializedFields()
    {
        joystickType.SetValueWithoutNotify(GameManager.Instance.gameSettings.joystickType switch
        {
            JoystickType.Floating => 0,
            JoystickType.Dynamic => 1,
            _ => 0
        });

        joystickSpeedSlider.SetValueWithoutNotify(GameManager.Instance.gameSettings.JoystickSpeed);
        _joystickSpeed.text = joystickSpeedSlider.value.ToString();

        spawnIntervalSlider.SetValueWithoutNotify(GameManager.Instance.gameSettings.SpawnInterval);
        ShowSpawnInterval();

        worldScaleSlider.SetValueWithoutNotify(GameManager.Instance.gameSettings.WorldScale);
        _worldScale.text = worldScaleSlider.value.ToString();

        savedSettings = CurrentSettings();
    }

    // SpawnInterval is the number of seconds between two enemies, so the page shows it with its unit
    private void ShowSpawnInterval() => _spawnInterval.text = $"{spawnIntervalSlider.value} s";

    private static string CurrentSettings() => JsonUtility.ToJson(GameManager.Instance.gameSettings);

    private void SaveIfChanged()
    {
        savePending = false;
        string settings = CurrentSettings();
        if (settings == savedSettings && !GameManager.Instance.SettingsSaveFailed)
            return;

        savedSettings = settings;
        GameManager.Instance.UpdateGameSettings();
    }

    // A held slider saves when it is released; a change with no press, such as a key, saves at once
    private void SaveUnlessHeld(Slider slider)
    {
        if (slider is SettingsSlider { IsHeld: true })
            savePending = true;
        else
            SaveIfChanged();
    }

    public void SetJoystickType(int joystickType)
    {
        GameManager.Instance.gameSettings.joystickType = joystickType switch
        {
            0 => JoystickType.Floating,
            1 => JoystickType.Dynamic,
            _ => JoystickType.Dynamic
        };
        SaveIfChanged();
    }

    public void SetJoystickSpeed(Single joystickSpeed)
    {
        GameManager.Instance.gameSettings.JoystickSpeed = joystickSpeed;
        _joystickSpeed.text = joystickSpeed.ToString();
        SaveUnlessHeld(joystickSpeedSlider);
    }

    public void SetSpawnInterval(Single spawnInterval)
    {
        spawnIntervalSlider.SetValueWithoutNotify(GameSettings.RoundSpawnInterval(spawnInterval)); // round it to the closest 0.1, without calling this handler again
        GameManager.Instance.gameSettings.SpawnInterval = spawnIntervalSlider.value;
        ShowSpawnInterval();
        SaveUnlessHeld(spawnIntervalSlider);
    }

    public void SetWorldScale(Single worldScale)
    {
        GameManager.Instance.gameSettings.WorldScale = worldScale;
        _worldScale.text = worldScale.ToString();
        SaveUnlessHeld(worldScaleSlider);
    }

    // called by a UI button to reset all the fildes' values to the default
    public void ResetGameSettings()
    {
        GameManager.Instance.ResetGameSettings();
        InitializedFields();
    }
}
