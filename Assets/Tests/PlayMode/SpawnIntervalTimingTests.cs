using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// A game starts with an enemy, and the next one comes 3 seconds later
[Category("combat")]
public class SpawnIntervalTimingTests : PlaySceneTest
{
    [UnityTest]
    public IEnumerator GameStart_AnEnemyComesAtOnce_AndTheNextOne3SecondsLater()
    {
        yield return AssertTheFirstTwoEnemiesAre3SecondsApart();
    }

    // The interval was a setting before #182, and the value that the player chose then no longer counts
    [Category("saves")]
    [UnityTest]
    public IEnumerator OldFileWithAnotherInterval_TheNextEnemyStillComes3SecondsLater()
    {
        WriteSave("gameSettings.json", "{\"joystickType\":1,\"JoystickSpeed\":12.0,\"SpawnInterval\":0.6,\"WorldScale\":1.0}");

        yield return AssertTheFirstTwoEnemiesAre3SecondsApart();
    }

    private IEnumerator AssertTheFirstTwoEnemiesAre3SecondsApart()
    {
        CreateManagers();
        yield return StartGame();

        // Counted from the load of the scene: the first frames after it are long, so a test sees the first enemy late
        yield return WaitFor(() => Object.FindFirstObjectByType<Enemy>() != null, "No first enemy");
        Assert.Less(Time.timeSinceLevelLoad, 1f, "Seconds until the first enemy");

        // Out of the way, so it cannot hurt the player and the next one found is the second
        Object.FindFirstObjectByType<Enemy>().gameObject.SetActive(false);
        Time.timeScale = 3;
        yield return WaitFor(() => Object.FindFirstObjectByType<Enemy>() != null, "No second enemy");

        Assert.AreEqual(3f, Time.timeSinceLevelLoad, 0.3f, "Seconds until the second enemy");
    }
}
