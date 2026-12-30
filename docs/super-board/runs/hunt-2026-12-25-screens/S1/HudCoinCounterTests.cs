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

    private Camera screen;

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
        CreateManagers();
        yield return StartGame();
        TMP_Text money = GameObject.Find("Money Text").GetComponent<TMP_Text>();

        // A canvas on a camera takes the size of that camera's texture as its screen (4:3 here)
        screen = new GameObject("Test Screen").AddComponent<Camera>();
        screen.targetTexture = new RenderTexture(1440, 1080, 24);
        Canvas hud = money.canvas.rootCanvas;
        hud.renderMode = RenderMode.ScreenSpaceCamera;
        hud.worldCamera = screen;

        for (int i = 0; i < CoinsCollected; i++)
            EventManager.Instance.MoneyChanged(CoinValue);
        EventManager.Instance.ScoreChanged(10);
        GameManager.Instance.GameOver();

        // The counter rolls to the total on unscaled time, also on Game Over
        string total = GameManager.Instance.currentPlayStats.Coins.ToString();
        Assert.AreEqual(5, total.Length, "Digits of the total");
        yield return WaitFor(() => money.text == total, "The counter did not reach the total");
        yield return null;
        Canvas.ForceUpdateCanvases();
        money.ForceMeshUpdate();

        RectTransform canvas = (RectTransform)hud.transform;
        Assert.AreEqual(4f / 3f, canvas.rect.width / canvas.rect.height, 0.01f, "Screen ratio");

        Assert.AreEqual(1, money.textInfo.lineCount, $"Lines of the coin counter that shows {total}");

        Vector2 min = canvas.InverseTransformPoint(money.transform.TransformPoint(money.textBounds.min));
        Vector2 max = canvas.InverseTransformPoint(money.transform.TransformPoint(money.textBounds.max));
        Assert.GreaterOrEqual(min.x, canvas.rect.xMin - Tolerance, "Left");
        Assert.LessOrEqual(max.x, canvas.rect.xMax + Tolerance, "Right");
        Assert.GreaterOrEqual(min.y, canvas.rect.yMin - Tolerance, "Bottom");
        Assert.LessOrEqual(max.y, canvas.rect.yMax + Tolerance, "Top");
    }
}
