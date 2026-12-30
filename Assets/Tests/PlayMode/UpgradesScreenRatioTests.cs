using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

// The coin counter of the Upgrades page stays clear of the upgrade rows and inside the panel on every screen (#131).
// The name of each stat is on one line, clear of the value and the slider beside it (#135).
[Category("upgrades")]
public class UpgradesScreenRatioTests : PlaySceneTest
{
    public enum Ratio { R4x3, R16x9, R20x9 }

    private const int Rows = 4;
    private const float MinGapToSlider = 8f;

    private Camera screen;
    private RectTransform canvas;
    private Transform page;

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
    public IEnumerator CoinCounter_At4x3_CoversNothingInTheRows()
    {
        yield return OpenUpgradesAt(Ratio.R4x3);

        (string name, Rect area)[] counter = Drawn(Child("Money Count"));
        Assert.AreEqual(2, counter.Length, "The counter draws an icon and a number");

        var covered = new List<string>();
        foreach (Transform row in Child("Fields"))
            foreach ((string name, Rect area) part in Drawn(row))
                foreach ((string name, Rect area) piece in counter)
                    if (piece.area.Overlaps(part.area))
                        covered.Add($"{piece.name} {piece.area} on {StatOf(row)}/{part.name} {part.area}");

        Assert.IsEmpty(covered, "The coin counter overlaps an upgrade row:\n" + string.Join("\n", covered));
    }

    [UnityTest]
    public IEnumerator PressOnTheMiddleOfEachArrow_At4x3_BuysTheUpgrade()
    {
        yield return OpenUpgradesAt(Ratio.R4x3);

        foreach (Transform row in Child("Fields"))
        {
            string stat = StatOf(row);
            float before = GameManager.Instance.playerStats.GetStatValue(stat);

            string hit = Press((RectTransform)row.GetComponentInChildren<Button>().transform);

            Assert.Greater(GameManager.Instance.playerStats.GetStatValue(stat), before,
                $"{stat} after a press on the middle of its arrow. The press landed on {hit}");
        }
    }

    [UnityTest]
    public IEnumerator CoinCounter_IsFullyInsideThePanel([Values] Ratio ratio)
    {
        yield return OpenUpgradesAt(ratio);

        Rect inside = Area((RectTransform)canvas.Find("Background Panel"));
        (string name, Rect area)[] counter = Drawn(Child("Money Count"));
        Assert.AreEqual(2, counter.Length, "The counter draws an icon and a number");
        foreach ((string name, Rect area) in counter)
        {
            Assert.GreaterOrEqual(area.xMin, inside.xMin, $"{name}, left");
            Assert.LessOrEqual(area.xMax, inside.xMax, $"{name}, right");
            Assert.GreaterOrEqual(area.yMin, inside.yMin, $"{name}, bottom");
            Assert.LessOrEqual(area.yMax, inside.yMax, $"{name}, top");
        }
    }

    [UnityTest]
    public IEnumerator CoinCounter_OnAScreenOfTheReferenceHeight_Is130BelowThePageCentre(
        [Values(Ratio.R16x9, Ratio.R20x9)] Ratio ratio)
    {
        yield return OpenUpgradesAt(ratio);

        RectTransform counter = (RectTransform)Child("Money Count");
        float centre = page.InverseTransformPoint(counter.TransformPoint(counter.rect.center)).y;

        Assert.AreEqual(-130, centre - ((RectTransform)page).rect.center.y, 0.5f);
    }

    [UnityTest]
    public IEnumerator EachStatName_IsOnOneLine([Values] Ratio ratio)
    {
        yield return OpenUpgradesAt(ratio);

        foreach (Transform row in Child("Fields"))
        {
            TMP_Text name = row.Find("Name").GetComponent<TMP_Text>();
            name.ForceMeshUpdate();
            Assert.AreEqual(1, name.textInfo.lineCount, $"Lines of '{name.text}'");
        }
    }

    [UnityTest]
    public IEnumerator EachStatName_IsClearOfItsSliderAndItsValue([Values] Ratio ratio)
    {
        yield return OpenUpgradesAt(ratio);

        var tooClose = new List<string>();
        foreach (Transform row in Child("Fields"))
        {
            TMP_Text name = row.Find("Name").GetComponent<TMP_Text>();
            Rect nameArea = TextArea(name);
            Rect valueArea = TextArea(row.Find("Value").GetComponent<TMP_Text>());
            // With the handle, which reaches past the track at its ends
            float slider = Drawn(row.Find("Slider")).Min(part => part.area.xMin);

            if (slider - nameArea.xMax < MinGapToSlider)
                tooClose.Add($"'{name.text}' ends at {nameArea.xMax:F1}, its slider starts at {slider:F1}");
            if (valueArea.xMax > nameArea.xMin)
                tooClose.Add($"'{name.text}' starts at {nameArea.xMin:F1}, its value ends at {valueArea.xMax:F1}");
        }

        Assert.IsEmpty(tooClose, "Names too close to what is beside them:\n" + string.Join("\n", tooClose));
    }

    private IEnumerator OpenUpgradesAt(Ratio ratio)
    {
        // A new player with enough coins for one upgrade of each stat
        WriteSave("progress.json", "{\"gameStats\":{\"GamesPlayed\":3,\"RecordScore\":200,\"TotalCoins\":40,\"TotalEnemiesKilled\":60}}");
        CreateManagers();
        yield return LoadMainMenu();

        // The canvas takes the size of this camera's texture as its screen, as in MenuScreenRatioTests
        screen = new GameObject("Test Screen").AddComponent<Camera>();
        int width = ratio == Ratio.R4x3 ? 1440 : ratio == Ratio.R16x9 ? 1920 : 2400;
        screen.targetTexture = new RenderTexture(width, 1080, 24);
        Canvas menu = Object.FindFirstObjectByType<CanvasScaler>().GetComponent<Canvas>();
        menu.renderMode = RenderMode.ScreenSpaceCamera;
        menu.worldCamera = screen;

        Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Upgrades);
        // The scaler reads the new size in Update
        yield return null;
        yield return null;
        Canvas.ForceUpdateCanvases();

        canvas = (RectTransform)menu.transform;
        page = canvas.Find("Background Panel/Upgrades Menu");
        Assert.AreEqual(width / 1080f, canvas.rect.width / canvas.rect.height, 0.01f, "The canvas has the ratio of the screen");
        Assert.AreEqual(Rows, Child("Fields").childCount, "Upgrade rows");
        Assert.AreEqual(40, GameManager.Instance.gameStats.TotalCoins, "Coins");
    }

    private Transform Child(string path)
    {
        Transform child = page.Find(path);
        Assert.IsNotNull(child, $"{path} is not on the Upgrades page");
        return child;
    }

    // The page builds one row for each stat, in the order of the list. The shown name is not the key (#135).
    private static string StatOf(Transform row) =>
        GameManager.Instance.playerStats.upgradableStats[row.GetSiblingIndex()].Name;

    // Sends a click to whatever is on top at the middle of the element, and returns its name
    private string Press(RectTransform element)
    {
        var finger = new PointerEventData(EventSystem.current)
        {
            position = RectTransformUtility.WorldToScreenPoint(screen, element.TransformPoint(element.rect.center))
        };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(finger, hits);
        Assert.IsNotEmpty(hits, "The press hit nothing");

        GameObject top = hits[0].gameObject;
        finger.pointerCurrentRaycast = hits[0];
        ExecuteEvents.ExecuteHierarchy(top, finger, ExecuteEvents.pointerClickHandler);
        return $"{top.transform.parent.name}/{top.name}";
    }

    // Every picture and every text line that is drawn, in canvas units. An empty text draws nothing.
    private (string name, Rect area)[] Drawn(Transform root) => root.GetComponentsInChildren<Graphic>()
        .Where(graphic => !(graphic is TMP_Text text) || !string.IsNullOrWhiteSpace(text.text))
        .Select(graphic => (graphic.name, graphic is TMP_Text text ? TextArea(text) : Area(graphic.rectTransform)))
        .ToArray();

    // The text lines themselves: the box of a text is much larger than what it draws
    private Rect TextArea(TMP_Text text)
    {
        text.ForceMeshUpdate();
        return InCanvas(text.transform, text.textBounds.min, text.textBounds.max);
    }

    private Rect Area(RectTransform element) => InCanvas(element, element.rect.min, element.rect.max);

    private Rect InCanvas(Transform element, Vector3 min, Vector3 max)
    {
        Vector2 from = canvas.InverseTransformPoint(element.TransformPoint(min));
        Vector2 to = canvas.InverseTransformPoint(element.TransformPoint(max));
        return new Rect(from, to - from);
    }
}
