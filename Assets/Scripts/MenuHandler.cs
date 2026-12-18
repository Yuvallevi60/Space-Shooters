using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuHandler : MonoBehaviour
{
    public enum MenuState
    {
        Main,
        Stats,
        Settings,
        Upgrades
    }

    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject statsPage;
    [SerializeField] private GameObject settingsPage;
    [SerializeField] private GameObject upgradesPage;


    private void Start()
    {
        ShowMenu((int)MenuState.Main);
    }

    public void Play()
    {
        GameManager.Instance.StartGame();
    }

    public void ShowMenu(int pageValue)
    {
        MenuState newState = (MenuState)pageValue;
        mainMenu.SetActive(newState == MenuState.Main);
        statsPage.SetActive(newState == MenuState.Stats);
        settingsPage.SetActive(newState == MenuState.Settings);
        upgradesPage.SetActive(newState == MenuState.Upgrades);
    }

    // Back on Stats, Settings or Upgrades; returns false (and changes nothing) on the main menu
    public bool CloseInnerPage()
    {
        if (mainMenu.activeSelf)
            return false;

        ShowMenu((int)MenuState.Main);
        return true;
    }
}
