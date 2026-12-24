using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatsMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gamesPlayed;
    [SerializeField] private TextMeshProUGUI recordScore;
    [SerializeField] private TextMeshProUGUI totalCoins;
    [SerializeField] private TextMeshProUGUI spentCoins;
    [SerializeField] private TextMeshProUGUI enemiesKilled;


    private void OnEnable()
    {
        SetStats();
    }

    public void ResetGameStats()
    {
        SaveManager.GiveUpUnreadProgress();

        GameManager.Instance.playerStats = new PlayerStats();
        GameManager.Instance.gameStats = new GameStats();
        GameManager.Instance.SaveProgress();

        SetStats();
    }

    private void SetStats()
    {
        gamesPlayed.text = $"Games Played: {GameManager.Instance.gameStats.GamesPlayed}";
        recordScore.text = $"Best Score: {GameManager.Instance.gameStats.RecordScore}";
        totalCoins.text = $"Total Coins: {GameManager.Instance.gameStats.TotalCoins}";
        spentCoins.text = $"Spent Coins: {GameManager.Instance.gameStats.SpentCoins}";
        enemiesKilled.text = $"Enemies Killed: {GameManager.Instance.gameStats.TotalEnemiesKilled}";
    }
}
