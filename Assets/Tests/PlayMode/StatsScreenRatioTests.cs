using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

// The lines of the Stats page are readable to their last digit (#132)
[Category("upgrades")]
public class StatsScreenRatioTests : PlaySceneTest
{
    public enum Ratio { R4x3, R16x9, R20x9 }

    private const int Lines = 5;
    private const float Tolerance = 0.5f;

    private const string ManyGames = "{\"gameStats\":{\"GamesPlayed\":1250,\"RecordScore\":21350,\"TotalCoins\":86540,\"SpentCoins\":220,\"TotalEnemiesKilled\":46800}}";
    private const string SixDigits = "{\"gameStats\":{\"GamesPlayed\":999999,\"RecordScore\":999999,\"TotalCoins\":999999,\"SpentCoins\":999999,\"TotalEnemiesKilled\":999999}}";

    private Camera screen;
    private RectTransform canvas;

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
    public IEnumerator EveryLine_OfAPlayerWithManyGames_IsNotCutAtItsSides([Values] Ratio ratio)
    {
        yield return OpenStatsAt(ratio, ManyGames);

        TMP_Text[] lines = StatsLines();
        StringAssert.Contains("46800", string.Join("\n", System.Array.ConvertAll(lines, line => line.text)));
        AssertNoneIsCut(lines);
    }

    [UnityTest]
    public IEnumerator EveryLine_WithSixDigits_IsNotCutAtItsSides([Values] Ratio ratio)
    {
        yield return OpenStatsAt(ratio, SixDigits);

        TMP_Text[] lines = StatsLines();
        foreach (TMP_Text line in lines)
            StringAssert.Contains("999999", line.text);
        AssertNoneIsCut(lines);
    }

    [UnityTest]
    public IEnumerator EveryLine_StartsAtTheSamePlace([Values] Ratio ratio)
    {
        yield return OpenStatsAt(ratio, ManyGames);

        // 1 unit for the shape of the first letter
        foreach (TMP_Text line in StatsLines())
            Assert.AreEqual(-222.8f, TextArea(line).xMin, 1f, $"Left end of '{line.text}'");
    }

    private TMP_Text[] StatsLines()
    {
        TMP_Text[] lines = canvas.Find("Background Panel/Stats Menu/Fields").GetComponentsInChildren<TMP_Text>();
        Assert.AreEqual(Lines, lines.Length, "Stats lines");
        return lines;
    }

    private void AssertNoneIsCut(TMP_Text[] lines)
    {
        var panel = (RectTransform)canvas.Find("Background Panel");
        var cut = new List<string>();
        foreach (TMP_Text line in lines)
        {
            Rect text = TextArea(line);

            // What limits a line: the panel, and every mask that the line is under
            var limits = new List<RectTransform> { panel };
            foreach (RectMask2D mask in line.GetComponentsInParent<RectMask2D>())
                limits.Add(mask.rectTransform);

            foreach (RectTransform limit in limits)
            {
                Rect visible = Area(limit);
                if (text.xMin < visible.xMin - Tolerance || text.xMax > visible.xMax + Tolerance)
                    cut.Add($"'{line.text}' is drawn from {text.xMin:F1} to {text.xMax:F1}, {limit.name} shows {visible.xMin:F1} to {visible.xMax:F1}");
            }
        }

        Assert.IsEmpty(cut, "Lines cut at the side:\n" + string.Join("\n", cut));
    }

    private IEnumerator OpenStatsAt(Ratio ratio, string progress)
    {
        WriteSave("progress.json", progress);
        CreateManagers();
        yield return LoadMainMenu();

        // The canvas takes the size of this camera's texture as its screen, as in MenuScreenRatioTests
        screen = new GameObject("Test Screen").AddComponent<Camera>();
        int width = ratio == Ratio.R4x3 ? 1440 : ratio == Ratio.R16x9 ? 1920 : 2400;
        screen.targetTexture = new RenderTexture(width, 1080, 24);
        Canvas menu = Object.FindFirstObjectByType<CanvasScaler>().GetComponent<Canvas>();
        menu.renderMode = RenderMode.ScreenSpaceCamera;
        menu.worldCamera = screen;

        Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Stats);
        // The scaler reads the new size in Update
        yield return null;
        yield return null;
        Canvas.ForceUpdateCanvases();

        canvas = (RectTransform)menu.transform;
        Assert.AreEqual(width / 1080f, canvas.rect.width / canvas.rect.height, 0.01f, "Canvas ratio");
    }

    // The text line itself: the box of a text is not what it draws
    private Rect TextArea(TMP_Text text)
    {
        text.ForceMeshUpdate();
        Assert.Greater(text.textInfo.characterCount, 0, $"{text.name} draws nothing");
        return InCanvas(text.transform, text.textBounds.min, text.textBounds.max);
    }

    private Rect Area(RectTransform element) => InCanvas(element, element.rect.min, element.rect.max);

    // In canvas units
    private Rect InCanvas(Transform element, Vector3 min, Vector3 max)
    {
        Vector2 from = canvas.InverseTransformPoint(element.TransformPoint(min));
        Vector2 to = canvas.InverseTransformPoint(element.TransformPoint(max));
        return new Rect(from, to - from);
    }
}
