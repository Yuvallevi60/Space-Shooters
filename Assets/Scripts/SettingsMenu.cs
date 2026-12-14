using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MenuHandler;

public class SettingsMenu : MonoBehaviour
{   
    [SerializeField] private TMP_Dropdown joystickType;

    [SerializeField] private Slider joystickSpeedSlider;
    [SerializeField] private TextMeshProUGUI _joystickSpeed;

    [SerializeField] private Slider spawnRateSlider;
    [SerializeField] private TextMeshProUGUI _spawnRate;

    [SerializeField] private Slider worldScaleSlider;
    [SerializeField] private TextMeshProUGUI _worldScale;

    private void Start()
    {      
        SetRangeWithoutNotify(joystickSpeedSlider, 5, 20);
        SetRangeWithoutNotify(spawnRateSlider, 0.1f, 5);
        SetRangeWithoutNotify(worldScaleSlider, 1, 3);

        InitializedFields();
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

        spawnRateSlider.SetValueWithoutNotify(GameManager.Instance.gameSettings.SpawnRate);
        _spawnRate.text = spawnRateSlider.value.ToString();

        worldScaleSlider.SetValueWithoutNotify(GameManager.Instance.gameSettings.WorldScale);
        _worldScale.text = worldScaleSlider.value.ToString();
    }

    public void SetJoystickType(int joystickType)
    {
        GameManager.Instance.gameSettings.joystickType = joystickType switch
        {
            0 => JoystickType.Floating,
            1 => JoystickType.Dynamic,
            _ => JoystickType.Dynamic
        };
        GameManager.Instance.UpdateGameSettings();
    }

    public void SetJoystickSpeed(Single joystickSpeed)
    {
        GameManager.Instance.gameSettings.JoystickSpeed = joystickSpeed;
        _joystickSpeed.text = joystickSpeed.ToString();
        GameManager.Instance.UpdateGameSettings();
    }

    public void SetSpawnRate(Single spawnRate)
    {
        spawnRateSlider.SetValueWithoutNotify((float)Math.Round(spawnRate, 1)); // round it to the closest 0.1, without calling this handler again
        GameManager.Instance.gameSettings.SpawnRate = spawnRateSlider.value;
        _spawnRate.text = spawnRateSlider.value.ToString();
        GameManager.Instance.UpdateGameSettings();
    }

    public void SetWorldScale(Single worldScale)
    {
        GameManager.Instance.gameSettings.WorldScale = worldScale;
        _worldScale.text = worldScale.ToString();
        GameManager.Instance.UpdateGameSettings();
    }

    // called by a UI button to reset all the fildes' values to the default
    public void ResetGameSettings()
    {
        GameManager.Instance.ResetGameSettings();
        InitializedFields();
    }
}
