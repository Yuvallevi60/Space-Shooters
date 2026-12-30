using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

// The Game Over and Game Pause titles have a black outline, so a white enemy behind them does not hide them (#134)
[Category("menus")]
public class MenuTitleOutlineTests : PlaySceneTest
{
    public enum Menu { Pause, GameOver, GameOverWithNewRecord }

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
    public IEnumerator Title_HasABlackOutline([Values] Menu menu)
    {
        yield return Open(menu);

        Material material = Title(menu).fontSharedMaterial;
        Assert.AreEqual(Color.black, material.GetColor(ShaderUtilities.ID_OutlineColor), "Outline color");
        Assert.Greater(material.GetFloat(ShaderUtilities.ID_OutlineWidth), 0f, "Outline width");
    }

    // 4:3, 16:9 and 20:9
    [UnityTest]
    public IEnumerator Title_KeepsItsLookAndPlace_OnOneLine(
        [Values] Menu menu, [Values(1440, 1920, 2400)] int screenWidth)
    {
        yield return Open(menu);

        // A canvas on a camera takes the size of that camera's texture as its screen
        screen = new GameObject("Test Screen").AddComponent<Camera>();
        screen.targetTexture = new RenderTexture(screenWidth, 1080, 24);
        Canvas canvas = Title(menu).canvas.rootCanvas;
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = screen;
        // The scaler reads the new size in Update
        yield return null;
        yield return null;
        Canvas.ForceUpdateCanvases();

        TMP_Text title = Title(menu);
        title.ForceMeshUpdate();
        Assert.AreEqual(Color.white, title.color, "Color");
        Assert.AreEqual(36f, title.fontSize, "Font size");
        Assert.AreEqual(new Vector2(0.5f, 1f), title.rectTransform.anchorMin, "Anchor min");
        Assert.AreEqual(new Vector2(0.5f, 1f), title.rectTransform.anchorMax, "Anchor max");
        Assert.AreEqual(new Vector2(0f, -100f), title.rectTransform.anchoredPosition, "Position");
        Assert.AreEqual(1, title.textInfo.lineCount, "Lines");
    }

    private IEnumerator Open(Menu menu)
    {
        CreateManagers();
        yield return StartGame();

        if (menu == Menu.Pause)
        {
            GameManager.Instance.Pause();
        }
        else
        {
            // The saves started empty, so any score is a new record and no score is not
            if (menu == Menu.GameOverWithNewRecord)
                EventManager.Instance.ScoreChanged(10);
            GameManager.Instance.GameOver();
            Assert.AreEqual(menu == Menu.GameOverWithNewRecord, GameObject.Find("New Record Text") != null,
                "New Record line");
        }

        yield return null;
    }

    // Only the open menu has an active title
    private static TMP_Text Title(Menu menu)
    {
        string text = menu == Menu.Pause ? "Game Pause" : "Game Over";
        TMP_Text title = Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).SingleOrDefault(t => t.text == text);
        Assert.IsNotNull(title, $"No {text} title on the screen");
        return title;
    }
}
