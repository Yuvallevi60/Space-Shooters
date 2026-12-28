using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

// The coin counter of a long run stays in one piece on the screen
[Category("menus")]
public class HudCoinCounterTests : PlaySceneTest
{
    // A coin is worth 1 to 5
    private const int CoinValue = 5;
    private const int CoinsCollected = 2000;
    private const float Tolerance = 0.5f;
    // Measured with the scene as it was before the fix (text wrapping on)
    private const float RightGap = 15f;

    private Camera screen;
    private TMP_Text money;

    [TearDown]
    public void RemoveScreen()
    {
        if (screen == null)
            return;

        RenderTexture texture = screen.targetTexture;
        Object.DestroyImmediate(screen.gameObject);
        Object.DestroyImmediate(texture);
    }

    [UnityTest]
    public IEnumerator CoinCounter_WithFiveDigitsOnTheNewRecordScreen_IsOneLineInsideTheScreen()
    {
        // 4:3
        yield return ShowCoins(1440, CoinsCollected);
        EventManager.Instance.ScoreChanged(10);
        GameManager.Instance.GameOver();
        yield return WaitForTotal();

        Assert.AreEqual(4f / 3f, Canvas.rect.width / Canvas.rect.height, 0.01f, "Screen ratio");
        AssertOneLineInsideTheScreen();
    }

    // 16:9 and 20:9
    [UnityTest]
    public IEnumerator CoinCounter_WithFiveDigitsOnAWideScreen_IsOneLineInsideTheScreen([Values(1920, 2400)] int width)
    {
        yield return ShowCoins(width, CoinsCollected);
        yield return WaitForTotal();

        Assert.AreEqual(width / 1080f, Canvas.rect.width / Canvas.rect.height, 0.01f, "Screen ratio");
        AssertOneLineInsideTheScreen();
    }

    [UnityTest]
    public IEnumerator CoinCounter_WithFourDigits_KeepsItsRightEdgeAndFontSize([Values(1440, 1920, 2400)] int width)
    {
        // 236 coins of 5 are 1180 coins
        yield return ShowCoins(width, 236);
        yield return WaitForTotal();

        Assert.AreEqual(36f, money.fontSize, "Font size");
        Assert.AreEqual(RightGap, Canvas.rect.xMax - TextCorner(money.textBounds.max).x, Tolerance,
            "Canvas units between the right edge of the text and of the screen");
    }

    private RectTransform Canvas => (RectTransform)money.canvas.rootCanvas.transform;

    private Vector2 TextCorner(Vector3 corner) => Canvas.InverseTransformPoint(money.transform.TransformPoint(corner));

    private IEnumerator ShowCoins(int screenWidth, int coins)
    {
        CreateManagers();
        yield return StartGame();
        money = GameObject.Find("Money Text").GetComponent<TMP_Text>();

        // A canvas on a camera takes the size of that camera's texture as its screen
        screen = new GameObject("Test Screen").AddComponent<Camera>();
        screen.targetTexture = new RenderTexture(screenWidth, 1080, 24);
        Canvas hud = money.canvas.rootCanvas;
        hud.renderMode = RenderMode.ScreenSpaceCamera;
        hud.worldCamera = screen;

        for (int i = 0; i < coins; i++)
            EventManager.Instance.MoneyChanged(CoinValue);
    }

    // The counter rolls to the total on unscaled time, also on Game Over
    private IEnumerator WaitForTotal()
    {
        string total = GameManager.Instance.currentPlayStats.Coins.ToString();
        yield return WaitFor(() => money.text == total, "The counter did not reach the total");
        yield return null;
        UnityEngine.Canvas.ForceUpdateCanvases();
        money.ForceMeshUpdate();
    }

    private void AssertOneLineInsideTheScreen()
    {
        Assert.AreEqual(5, money.text.Length, "Digits of the total");
        Assert.AreEqual(1, money.textInfo.lineCount, $"Lines of the coin counter that shows {money.text}");

        Vector2 min = TextCorner(money.textBounds.min);
        Vector2 max = TextCorner(money.textBounds.max);
        Assert.GreaterOrEqual(min.x, Canvas.rect.xMin - Tolerance, "Left");
        Assert.LessOrEqual(max.x, Canvas.rect.xMax + Tolerance, "Right");
        Assert.GreaterOrEqual(min.y, Canvas.rect.yMin - Tolerance, "Bottom");
        Assert.LessOrEqual(max.y, Canvas.rect.yMax + Tolerance, "Top");
    }
}
