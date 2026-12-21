using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

// Score and coins are counted once per event, with or without the HUD (#97)
[Category("flow")]
public class ScoreKeeperTests : PlaySceneTest
{
    private const float HudTimeout = 2f;

    [UnityTest]
    public IEnumerator ScoreAndMoney_WithHudEnabled_AreCountedOnce()
    {
        CreateManagers();
        yield return StartGame();

        AssertCountedOnce();
    }

    [UnityTest]
    public IEnumerator ScoreAndMoney_WithHudDisabled_AreStillCountedOnce()
    {
        CreateManagers();
        yield return StartGame();

        Object.FindFirstObjectByType<UIManager>().enabled = false;

        AssertCountedOnce();
    }

    [UnityTest]
    public IEnumerator ScoreAndMoney_HudTextsShowTheNewTotals()
    {
        CreateManagers();
        yield return StartGame();

        // Freeze play, so no enemy or coin adds to the totals; the HUD rolls on unscaled time
        Time.timeScale = 0;
        CurrentPlayStats stats = GameManager.Instance.currentPlayStats;
        Assert.AreEqual(0, stats.Score, "Score before the events");
        Assert.AreEqual(0, stats.Coins, "Coins before the events");

        EventManager.Instance.ScoreChanged(10);
        EventManager.Instance.MoneyChanged(4);

        TextMeshProUGUI scoreText = GameObject.Find("Score Text").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI moneyText = GameObject.Find("Money Text").GetComponent<TextMeshProUGUI>();
        float deadline = Time.realtimeSinceStartup + HudTimeout;
        while (scoreText.text != "10" || moneyText.text != "4")
        {
            Assert.Less(Time.realtimeSinceStartup, deadline,
                $"HUD shows score '{scoreText.text}' and coins '{moneyText.text}', expected '10' and '4'");
            yield return null;
        }
    }

    // Before and after in the same frame, so nothing else in the game adds to the totals
    private static void AssertCountedOnce()
    {
        CurrentPlayStats stats = GameManager.Instance.currentPlayStats;
        int score = stats.Score;
        int coins = stats.Coins;

        EventManager.Instance.ScoreChanged(5);
        EventManager.Instance.MoneyChanged(3);

        Assert.AreEqual(score + 5, stats.Score, "Score");
        Assert.AreEqual(coins + 3, stats.Coins, "Coins");
    }
}
