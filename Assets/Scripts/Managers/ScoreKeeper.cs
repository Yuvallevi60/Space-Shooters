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

    // GameOver saves the totals during the deadly hit, and the rest of that physics step still runs,
    // so whatever arrives after it must not count
    private void AddScore(int points)
    {
        if (GameManager.Instance.State == GameState.GameOver)
            return;

        GameManager.Instance.currentPlayStats.Score += points;
    }

    private void AddMoney(int amount)
    {
        if (GameManager.Instance.State == GameState.GameOver)
            return;

        GameManager.Instance.currentPlayStats.Coins += amount;
    }
}
