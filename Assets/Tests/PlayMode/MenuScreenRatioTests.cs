using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

// The MainMenu pages keep the 16:9 height on a wider screen, so the Settings rows stay clear of the Default button (#75)
[Category("menus")]
public class MenuScreenRatioTests : PlaySceneTest
{
    public enum Ratio { R16x9, R20x9 }

    private const float MinGap = 8f;
    private const float Tolerance = 0.5f;

    private Camera screen;
    private RectTransform canvas;
    private Transform panel;
    private Transform settings;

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
    public IEnumerator Canvas_GetsWiderOnAWiderScreen_AndKeepsItsHeight([Values] Ratio ratio)
    {
        yield return OpenSettingsAt(ratio);

        Assert.AreEqual(ratio == Ratio.R16x9 ? 800 : 1000, canvas.rect.width, Tolerance, "Width");
        Assert.AreEqual(450, canvas.rect.height, Tolerance, "Height");
    }

    [Category("settings")]
    [UnityTest]
    public IEnumerator Settings_FromTheTitleDownToDefault_HaveAGapBetweenThem([Values] Ratio ratio)
    {
        yield return OpenSettingsAt(ratio);

        (string name, Rect area)[] column = Column();
        for (int i = 1; i < column.Length; i++)
        {
            float gap = column[i - 1].area.yMin - column[i].area.yMax;
            Assert.GreaterOrEqual(gap, MinGap, $"Gap between {column[i - 1].name} and {column[i].name}");
        }
    }

    [Category("settings")]
    [UnityTest]
    public IEnumerator Settings_AreFullyInsideThePanel([Values] Ratio ratio)
    {
        yield return OpenSettingsAt(ratio);

        Rect inside = Area((RectTransform)panel);
        foreach ((string name, Rect area) in Column().Append(("Return Button", Area(Child("Return Button")))))
        {
            Assert.GreaterOrEqual(area.xMin, inside.xMin, $"{name}, left");
            Assert.LessOrEqual(area.xMax, inside.xMax, $"{name}, right");
            Assert.GreaterOrEqual(area.yMin, inside.yMin, $"{name}, bottom");
            Assert.LessOrEqual(area.yMax, inside.yMax, $"{name}, top");
        }
    }

    [Category("settings")]
    [UnityTest]
    public IEnumerator Settings_HaveThreeRows_SpreadEvenly()
    {
        yield return OpenSettingsAt(Ratio.R16x9);

        RectTransform[] rows = Child("Fields").Cast<RectTransform>().ToArray();
        CollectionAssert.AreEqual(new[] { "Joystick Type", "Joystick Speed", "World Scale" }, rows.Select(row => row.name));
        Assert.AreEqual(rows[0].anchoredPosition.y - rows[1].anchoredPosition.y, rows[1].anchoredPosition.y - rows[2].anchoredPosition.y, Tolerance, "Space between the rows");
    }

    // The longest label of the column and a value with a decimal point, so the widest the row gets
    [Category("settings")]
    [UnityTest]
    public IEnumerator SpawnRow_LabelValueAndSliderDoNotTouch([Values] Ratio ratio)
    {
        yield return OpenSettingsAt(ratio);

        Slider slider = Child("Fields/Spawn Interval/Slider").GetComponent<Slider>();
        slider.value = 4.8f;
        Canvas.ForceUpdateCanvases();

        Rect name = TextArea(Child("Fields/Spawn Interval/Name Text").GetComponent<TMP_Text>());
        Rect value = TextArea(Child("Fields/Spawn Interval/Value Name").GetComponent<TMP_Text>());
        // The handle reaches past the track at its ends
        slider.value = slider.minValue;
        Canvas.ForceUpdateCanvases();
        Rect handle = Area(slider.handleRect);

        Assert.Greater(value.xMin - name.xMax, 4, "Space between the label and the value");
        Assert.Greater(handle.xMin - value.xMax, 4, "Space between the value and the slider");
    }

    private IEnumerator OpenSettingsAt(Ratio ratio)
    {
        CreateManagers();
        yield return LoadMainMenu();

        // A test cannot count on the size of the Game view. A canvas on a camera takes that camera's
        // size as its screen, so the scene's own Canvas Scaler scales it for the size of this texture.
        screen = new GameObject("Test Screen").AddComponent<Camera>();
        screen.targetTexture = new RenderTexture(ratio == Ratio.R16x9 ? 1920 : 2400, 1080, 24);
        Canvas menu = Object.FindFirstObjectByType<CanvasScaler>().GetComponent<Canvas>();
        menu.renderMode = RenderMode.ScreenSpaceCamera;
        menu.worldCamera = screen;

        Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
        // The scaler reads the new size in Update, and the page writes its values in Start
        yield return null;
        yield return null;
        Canvas.ForceUpdateCanvases();

        canvas = (RectTransform)menu.transform;
        panel = canvas.Find("Background Panel");
        settings = panel.Find("Settings Menu");
    }

    // The title, the four rows and the Default button, from top to bottom
    private (string name, Rect area)[] Column() => new[]
    {
        ("Headline", TextArea(Child("Headline").GetComponent<TMP_Text>())),
        ("Joystick Type", RowArea("Joystick Type")),
        ("Joystick Speed", RowArea("Joystick Speed")),
        ("Spawn Interval", RowArea("Spawn Interval")),
        ("World Scale", RowArea("World Scale")),
        ("Default Button", Area(Child("Default Button")))
    };

    private RectTransform Child(string path)
    {
        Transform child = settings.Find(path);
        Assert.IsNotNull(child, $"{path} is not on the Settings page");
        return (RectTransform)child;
    }

    // The texts of a row as drawn, and the rect of its slider or list
    private Rect RowArea(string name)
    {
        RectTransform row = Child("Fields/" + name);
        Selectable control = row.GetComponentInChildren<Selectable>();
        return row.GetComponentsInChildren<TMP_Text>()
            .Select(TextArea)
            .Aggregate(Area((RectTransform)control.transform), Union);
    }

    // The text lines themselves: the box of a text is much larger than what it draws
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

    private static Rect Union(Rect a, Rect b) =>
        Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax));
}
