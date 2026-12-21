using UnityEngine;

// Counts the score and coins of the current game; the HUD (UIManager) only shows them.
// Lives in PlayScene, so it exists exactly while a game can raise these events.
public class ScoreKeeper : MonoBehaviour
{
    private void OnEnable()
    {
        EventManager.Instance.OnScoreChanged += AddScore;
        EventManager.Instance.OnMoneyChanged += AddMoney;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnScoreChanged -= AddScore;
        EventManager.Instance.OnMoneyChanged -= AddMoney;
    }

    private void AddScore(int points)
    {
        GameManager.Instance.currentPlayStats.Score += points;
    }

    private void AddMoney(int amount)
    {
        GameManager.Instance.currentPlayStats.Coins += amount;
    }
}
