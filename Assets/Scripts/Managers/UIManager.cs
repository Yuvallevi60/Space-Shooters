using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ScoreText;
    [SerializeField] private TextMeshProUGUI MoneyText;

    // How long the HUD counters take to roll to a new value, whatever the gap size
    [SerializeField] private float catchUpTime = 0.5f;

    [SerializeField] private GameObject PauseMenu;

    private readonly RollingCounter scoreCounter = new RollingCounter();
    private readonly RollingCounter moneyCounter = new RollingCounter();


    private void OnEnable()
    {
        EventManager.Instance.OnScoreChanged += AddScore;
        EventManager.Instance.OnMoneyChanged += AddMoney;
        EventManager.Instance.OnGameStateChanged += OnGameStateChanged;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnScoreChanged -= AddScore;
        EventManager.Instance.OnMoneyChanged -= AddMoney;
        EventManager.Instance.OnGameStateChanged -= OnGameStateChanged;
    }

    public void Update()
    {
        CurrentPlayStats stats = GameManager.Instance.currentPlayStats;
        if (stats == null)
            return;

        // Unscaled time, so the counters still finish while paused / on Game Over (timeScale 0)
        float deltaTime = Time.unscaledDeltaTime;
        scoreCounter.Tick(ScoreText, stats.Score, catchUpTime, deltaTime);
        moneyCounter.Tick(MoneyText, stats.Coins, catchUpTime, deltaTime);
    }


    public void AddScore(int points)
    {
        GameManager.Instance.currentPlayStats.Score += points;
    }

    public void AddMoney(int amount)
    {
        GameManager.Instance.currentPlayStats.Coins += amount;
    }

    public void TogglePauseMenu(bool toggle)
    {
        PauseMenu.SetActive(toggle);
    }

    // The pause menu is shown exactly while the game is Paused (resume or End Game hides it)
    private void OnGameStateChanged(GameState from, GameState to)
    {
        if (to == GameState.Paused)
            TogglePauseMenu(true);
        else if (from == GameState.Paused)
            TogglePauseMenu(false);
    }


    // A displayed number that rolls toward the real value instead of jumping to it
    private class RollingCounter
    {
        // Keeps a tiny leftover gap (e.g. 4.8 -> 5) from crawling
        private const float MinSpeed = 1f;

        private float shownValue;
        private int target;
        private float speed;
        private int lastWritten = int.MinValue; // forces the first write

        public void Tick(TextMeshProUGUI text, int newTarget, float catchUpTime, float deltaTime)
        {
            // Recompute the speed only when the target moves, so every gap closes in about catchUpTime
            if (newTarget != target)
            {
                target = newTarget;
                speed = catchUpTime > 0f
                    ? Mathf.Max(Mathf.Abs(target - shownValue) / catchUpTime, MinSpeed)
                    : float.PositiveInfinity;
            }

            // MoveTowards lands exactly on the target, in either direction
            shownValue = Mathf.MoveTowards(shownValue, target, speed * deltaTime);

            // Truncate toward zero, so we never show a number before reaching it
            int shown = (int)shownValue;

            // Only build a new string when the visible number changes
            if (shown != lastWritten)
            {
                lastWritten = shown;
                text.text = shown.ToString();
            }
        }
    }
}
