using System.Collections;
using System.IO;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

// A setting whose save failed must reach the disk when the player chooses it again and saving works.
// The tests send the pointer events that Unity's input module sends, to a slider of the real MainMenu.
[Category("settings")][Category("saves")]
public class SettingsSaveRetryTests : SettingsSliderTest
{
    public enum Leaving { FocusLossAndPause, FocusLossOnly, PauseOnly }

    private const float StartSpeed = 12f;
    private const float ChosenSpeed = 20f;

    [TearDown]
    public void RestoreLogChecksAndReads()
    {
        LogAssert.ignoreFailingMessages = false;
        SaveManager.readFile = File.ReadAllText;
    }

    [UnityTest]
    public IEnumerator SameValueChosenAgainAfterAFailedSave_ReachesTheDisk()
    {
        yield return OpenSettingsAtStartSpeed();
        BlockSaves();
        ChooseSpeed();
        Assert.AreEqual(StartSpeed, SpeedOnDisk(), "The save was meant to fail");

        // Saving works again
        UnblockSaves();
        ChooseSpeed();

        // Close Settings, so a fix may also save there
        CloseSettings();
        yield return null;

        Assert.AreEqual(ChosenSpeed, SpeedOnDisk(), "Joystick speed in the settings file, after saving worked again");
    }

    [UnityTest]
    public IEnumerator ClosingSettingsAfterAFailedSave_WritesTheChosenValue()
    {
        yield return OpenSettingsAtStartSpeed();
        BlockSaves();
        ChooseSpeed();
        Assert.AreEqual(StartSpeed, SpeedOnDisk(), "The save was meant to fail");

        UnblockSaves();
        CloseSettings();

        Assert.AreEqual(ChosenSpeed, SpeedOnDisk(), "Joystick speed in the settings file, after closing Settings");
    }

    // The new page shows the values in memory, so it cannot know by itself that they are not on the disk
    [UnityTest]
    public IEnumerator SameValueChosenAfterMainMenuLoadsAgain_ReachesTheDisk()
    {
        yield return OpenSettingsAtStartSpeed();
        BlockSaves();
        ChooseSpeed();
        CloseSettings();
        Assert.AreEqual(StartSpeed, SpeedOnDisk(), "The saves were meant to fail");

        yield return LoadMainMenu();
        UnblockSaves();
        yield return ShowSettings();
        Assert.AreEqual(ChosenSpeed, slider.value, "The new page does not show the value in memory");
        Assert.AreEqual(StartSpeed, SpeedOnDisk(), "Opening Settings saved");
        ChooseSpeed();

        Assert.AreEqual(ChosenSpeed, SpeedOnDisk(), "Joystick speed in the settings file, after the release");
    }

    [UnityTest]
    public IEnumerator SameValueAndClosingAfterASuccessfulSave_WriteNothing([Values] bool firstSaveFails)
    {
        yield return OpenSettingsAtStartSpeed();
        if (firstSaveFails)
        {
            BlockSaves();
            ChooseSpeed();
            UnblockSaves();
        }
        ChooseSpeed();
        Assert.AreEqual(ChosenSpeed, SpeedOnDisk(), "Setup: the last save must succeed");

        // Any later write would bring the file back
        File.Delete(SettingsPath);
        ChooseSpeed();
        Assert.IsFalse(File.Exists(SettingsPath), "The release on the same value saved");
        CloseSettings();
        Assert.IsFalse(File.Exists(SettingsPath), "Closing Settings saved");
    }

    // Leaving the app sends a focus loss and a pause; the app can also get only one of them
    [UnityTest]
    public IEnumerator LeavingTheAppAfterAFailedSave_WritesTheChosenValueOnce([Values] Leaving leaving)
    {
        yield return OpenSettingsAtStartSpeed();
        BlockSaves();
        ChooseSpeed();
        Assert.AreEqual(StartSpeed, SpeedOnDisk(), "The save was meant to fail");

        UnblockSaves();
        saves = 0;
        Leave(leaving);

        Assert.AreEqual(ChosenSpeed, SpeedOnDisk(), "Joystick speed in the settings file, after leaving the app");
        Assert.AreEqual(1, saves, "Saves after leaving the app");
    }

    [UnityTest]
    public IEnumerator LeavingTheAppAfterASuccessfulSave_WritesNothing()
    {
        yield return OpenSettingsAtStartSpeed();
        ChooseSpeed();
        Assert.AreEqual(ChosenSpeed, SpeedOnDisk(), "Setup: the save must succeed");

        saves = 0;
        LeaveApp();

        Assert.AreEqual(0, saves);
    }

    // The focus loss and the pause each try once, also when the focus loss ends a press
    [UnityTest]
    public IEnumerator LeavingTheAppWhileSavesKeepFailing_TriesTwice([Values] bool duringAPress)
    {
        yield return OpenSettingsAtStartSpeed();
        BlockSaves();
        ChooseSpeed();
        if (duringAPress)
            Press(TrackPosition(0));

        saves = 0;
        LeaveApp();
        int tries = saves;
        // The teardown closes Settings, which tries again
        UnblockSaves();

        Assert.AreEqual(2, tries);
    }

    [UnityTest]
    public IEnumerator ClosingSettingsAfterAFailedReset_WritesTheDefaults()
    {
        yield return OpenSettingsAtStartSpeed();
        BlockSaves();
        Object.FindFirstObjectByType<SettingsMenu>().ResetGameSettings();
        Assert.AreEqual(StartSpeed, SpeedOnDisk(), "The save was meant to fail");

        UnblockSaves();
        CloseSettings();

        Assert.AreEqual(JsonUtility.ToJson(new GameSettings()), File.ReadAllText(SettingsPath));
    }

    [UnityTest]
    public IEnumerator ClosingSettingsAfterAFailedJoystickTypeChange_WritesTheChosenType()
    {
        const string Dynamic = "\"joystickType\":2";
        yield return OpenSettingsAtStartSpeed();
        BlockSaves();
        GameObject.Find("Settings Menu").GetComponentInChildren<TMP_Dropdown>().value = 1;
        StringAssert.DoesNotContain(Dynamic, File.ReadAllText(SettingsPath), "The save was meant to fail");

        UnblockSaves();
        CloseSettings();

        StringAssert.Contains(Dynamic, File.ReadAllText(SettingsPath));
    }

    // The save is skipped to protect a file that could not be read at startup; there is nothing to retry
    [UnityTest]
    public IEnumerator SaveSkippedForAnUnreadFile_IsNotAFailedSave()
    {
        SaveManager.readFile = path => throw new IOException("read refused");
        LogAssert.ignoreFailingMessages = true;
        yield return OpenSettingsAtStartSpeed();
        SaveManager.readFile = File.ReadAllText;
        LogAssert.ignoreFailingMessages = false;

        ChooseSpeed();

        Assert.AreEqual(StartSpeed, SpeedOnDisk(), "The save was meant to be skipped");
        Assert.IsFalse(GameManager.Instance.SettingsSaveFailed, "The skipped save counts as a failed one");
    }

    private IEnumerator OpenSettingsAtStartSpeed()
    {
        WriteSave("gameSettings.json", "{\"joystickType\":0,\"JoystickSpeed\":12.0,\"SpawnInterval\":2.5,\"WorldScale\":2.0}");
        CreateManagers();
        CountSaves();
        yield return LoadMainMenu();
        yield return ShowSettings();
    }

    // Returns once the page has run its Start and its layout
    private IEnumerator ShowSettings()
    {
        Object.FindFirstObjectByType<MenuHandler>().ShowMenu((int)MenuHandler.MenuState.Settings);
        yield return null;
        yield return null;
        slider = GameObject.Find("Settings Menu").transform.Find("Fields/Joystick Speed/Slider").GetComponent<Slider>();
    }

    private static void Leave(Leaving leaving)
    {
        if (leaving == Leaving.FocusLossOnly)
            SendToAll("OnApplicationFocus", false);
        else if (leaving == Leaving.PauseOnly)
            SendToAll("OnApplicationPause", true);
        else
            LeaveApp();
    }

    private static void CloseSettings()
    {
        GameManager.Instance.HandleEscape();
        Assert.IsNull(GameObject.Find("Settings Menu"), "Back did not close Settings");
    }

    // Drags the slider away and to the end, then releases it
    private void ChooseSpeed()
    {
        PointerEventData finger = Press(HandlePosition());
        Drag(finger, TrackPosition(0.5f));
        Assert.AreNotEqual(ChosenSpeed, slider.value, "The drag did not move the slider away");
        Drag(finger, TrackPosition(1));
        Release(finger);
        Assert.AreEqual(ChosenSpeed, slider.value, "The drag did not reach the end of the slider");
    }

    private static string SettingsPath => Path.Combine(SaveManager.SaveFolder, "gameSettings.json");

    // A folder with the name of the temp file makes the write fail, as a full storage does.
    // How often a blocked save is tried, and so logged, is not what these tests check.
    private static void BlockSaves()
    {
        Directory.CreateDirectory(SettingsPath + ".tmp");
        LogAssert.ignoreFailingMessages = true;
    }

    private static void UnblockSaves()
    {
        Directory.Delete(SettingsPath + ".tmp");
        LogAssert.ignoreFailingMessages = false;
    }

    private static float SpeedOnDisk() =>
        JsonUtility.FromJson<GameSettings>(File.ReadAllText(SettingsPath)).JoystickSpeed;
}
