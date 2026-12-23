using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// A damaged save whose backup copy is refused must still end in defaults, not in an exception.
[Category("saves")]
public class BadSaveBackupTests
{
    private string dir;
    private GameObject managers;
    private SaveManager saveManager;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "BadSaveBackupTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        SaveManager.SaveFolder = dir;
        managers = new GameObject("Managers");
        saveManager = managers.AddComponent<SaveManager>();
    }

    [TearDown]
    public void TearDown()
    {
        LogAssert.ignoreFailingMessages = false;
        SaveManager.SaveFolder = null;
        UnityEngine.Object.DestroyImmediate(managers);
        // A read-only file cannot be deleted on Windows
        foreach (string file in Directory.GetFiles(dir))
            File.SetAttributes(file, FileAttributes.Normal);
        Directory.Delete(dir, true);
    }

    [Test]
    public void DamagedReadOnlySave_LoadedAtTwoLaunches_GivesDefaultsBothTimes()
    {
        // The first load copies the file, with its read-only mark, to playerStats.json.corrupt.
        // The second load then has to copy over that read-only file.
        string path = Path.Combine(dir, "playerStats.json");
        File.WriteAllText(path, "{ damaged");
        File.SetAttributes(path, FileAttributes.ReadOnly);
        // The game may log that it could not write the file; only the result of the load matters here
        LogAssert.ignoreFailingMessages = true;

        PlayerStats first = null;
        PlayerStats second = null;
        Assert.DoesNotThrow(() => first = saveManager.LoadPlayerStats(), "First launch");
        Assert.DoesNotThrow(() => second = saveManager.LoadPlayerStats(), "Second launch");

        float defaultStrength = new PlayerStats().GetStatValue("Strength");
        Assert.AreEqual(defaultStrength, first.GetStatValue("Strength"));
        Assert.AreEqual(defaultStrength, second.GetStatValue("Strength"));
    }
}
