using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

// The enemy spawn setting changes the game in the direction that its label on the Settings page promises
[Category("settings")]
public class SpawnIntervalSettingTests : PlaySceneTest
{
    private string label;
    private float secondsBetweenEnemies;

    [UnityTest]
    public IEnumerator HigherValue_ChangesTheEnemiesAsTheLabelSays()
    {
        CreateManagers();
        yield return LoadMainMenu();

        yield return PlayWithSliderAt(0.25f);
        float atLowValue = secondsBetweenEnemies;

        GameManager.Instance.GameOver();
        GameManager.Instance.ReturnToMenu();
        yield return WaitFor(() => Object.FindFirstObjectByType<MenuHandler>() != null, "MainMenu did not load");
        yield return null;

        yield return PlayWithSliderAt(1);
        float atHighValue = secondsBetweenEnemies;

        // A rate counts enemies in a time, so a higher one means a shorter wait. A label that names the wait
        // itself (an interval) promises the opposite.
        string result = $"Seconds between enemies under the label '{label}', at a low and at the highest value";
        if (label.ToLowerInvariant().Contains("rate"))
            Assert.Less(atHighValue, atLowValue, result);
        else
            Assert.Greater(atHighValue, atLowValue, result);
    }

    // Sets the slider on the real Settings page, presses Play and measures the wait from the first enemy to the second
    private IEnumerator PlayWithSliderAt(float along)
    {
        Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
        yield return null;
        yield return null;
        Transform row = GameObject.Find("Settings Menu").transform.Find("Fields/Spawn Interval");
        label = row.Find("Name Text").GetComponent<TMP_Text>().text;
        row.Find("Slider").GetComponent<Slider>().normalizedValue = along;

        yield return StartGame();
        Time.timeScale = 10;
        yield return WaitFor(() => Object.FindFirstObjectByType<Enemy>() != null, "No first enemy");
        float firstAt = Time.time;

        // Out of the way, so it cannot hurt the player and the next one found is the second
        Object.FindFirstObjectByType<Enemy>().gameObject.SetActive(false);
        yield return WaitFor(() => Object.FindFirstObjectByType<Enemy>() != null, "No second enemy");
        secondsBetweenEnemies = Time.time - firstAt;
    }
}
