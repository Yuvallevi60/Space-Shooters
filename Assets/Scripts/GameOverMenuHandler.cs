using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenuHandler : MonoBehaviour
{
    [SerializeField] private GameObject GameOverMenu; //UI object
    [SerializeField] private GameObject NewRecordText;

    private void OnEnable()
    {
        EventManager.Instance.OnGameStateChanged += OnGameStateChanged;
        EventManager.Instance.OnRecordBreak += ToggleNewRecordText;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnGameStateChanged -= OnGameStateChanged;
        EventManager.Instance.OnRecordBreak -= ToggleNewRecordText;
    }

    // Open only once GameManager accepted the Game Over (stats and New Record are already updated)
    private void OnGameStateChanged(GameState from, GameState to)
    {
        if (to == GameState.GameOver)
            OpenMenu();
    }

    // active or deactive the menu
    public void OpenMenu()
    {
        GameOverMenu.SetActive(true);
    }

    // restart the game
    public void Restart()
    {
        GameManager.Instance.StartGame();
    }

    // return to the main menu
    public void EndGame()
    {
        GameOverMenu.SetActive(false);
        GameManager.Instance.ReturnToMenu();
    }

    public void ToggleNewRecordText(bool value)
    {
        NewRecordText.SetActive(value);
    }
}
