using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// The saved spawn setting is still the number of seconds between two enemies
[Category("settings"), Category("combat")]
public class SpawnIntervalTimingTests : PlaySceneTest
{
    [UnityTest]
    public IEnumerator SettingAt3_AnEnemyComesEvery3Seconds()
    {
        WriteSave("gameSettings.json", JsonUtility.ToJson(new GameSettings { SpawnInterval = 3 }));
        CreateManagers();
        yield return StartGame();
        Time.timeScale = 3;

        yield return WaitFor(() => Object.FindFirstObjectByType<Enemy>() != null, "No first enemy");
        float firstAt = Time.time;

        // Out of the way, so it cannot hurt the player and the next one found is the second
        Object.FindFirstObjectByType<Enemy>().gameObject.SetActive(false);
        yield return WaitFor(() => Object.FindFirstObjectByType<Enemy>() != null, "No second enemy");

        Assert.AreEqual(3f, Time.time - firstAt, 0.3f, "Seconds between two enemies");
    }
}
