using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradesMenu : MonoBehaviour
{

    [SerializeField] private Transform updateTemplate;
    [SerializeField] private Transform updatesContainer;

    [SerializeField] private TextMeshProUGUI _coinsAmount;

    [SerializeField] private float _upgradePrice;
    [SerializeField] private float _upgradeValue;


    private void Awake()
    {
        updateTemplate.gameObject.SetActive(false);   
    }

    private void OnEnable()
    {
        foreach (UpgradableStat stat in GameManager.Instance.playerStats.upgradableStats)
            CreateUpgradeField(stat);
        _coinsAmount.text = GameManager.Instance.gameStats.TotalCoins.ToString();
    }

    private void OnDisable()
    {
        foreach (Transform child in updatesContainer)
            Destroy(child.gameObject);
    }


    private void CreateUpgradeField(UpgradableStat upgradeStat)
    {
        Transform upgrdeTransform = Instantiate(updateTemplate, updatesContainer);
        upgrdeTransform.gameObject.SetActive(true);

        upgrdeTransform.Find("Name").GetComponent<TextMeshProUGUI>().SetText(DisplayName(upgradeStat.Name));

        TextMeshProUGUI value = upgrdeTransform.Find("Value").GetComponent<TextMeshProUGUI>();
        value.SetText(upgradeStat.Value.ToString());

        Slider sliderTransform = upgrdeTransform.Find("Slider").GetComponent<Slider>();
        sliderTransform.minValue = upgradeStat.MinValue;
        sliderTransform.maxValue = upgradeStat.MaxValue;
        sliderTransform.value = upgradeStat.Value;

        Button button = upgrdeTransform.Find("Button").GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            if (TryUpgrade(upgradeStat.Name)) // return true if the stat upgraded
            {
                value.text = upgradeStat.Value.ToString();
                sliderTransform.value = upgradeStat.Value;
            }
        });
    }


    // The name of a stat is its key in the code and in the save file. The page shows this text instead.
    private static string DisplayName(string statName) => statName switch
    {
        StatNames.MaxHealth => "Max Health",
        StatNames.HealRate => "Heal Rate",
        _ => statName
    };


    private bool TryUpgrade(string stateName)
    {
        if (_upgradePrice > GameManager.Instance.gameStats.TotalCoins)
            return false;

        bool result = GameManager.Instance.playerStats.UpgradeStat(stateName, _upgradeValue); // check if stat exists and NOT updated to its max
        if (result) 
        {
            GameManager.Instance.gameStats.TotalCoins -= _upgradePrice;
            GameManager.Instance.gameStats.SpentCoins += _upgradePrice;
            GameManager.Instance.SaveProgress();

            _coinsAmount.text = GameManager.Instance.gameStats.TotalCoins.ToString();
        }
        return result;
    }
}
