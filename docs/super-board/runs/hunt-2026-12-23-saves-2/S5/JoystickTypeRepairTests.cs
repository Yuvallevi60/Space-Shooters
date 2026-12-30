using System;
using System.IO;
using NUnit.Framework;

// A settings file with the Fixed joystick, which Settings does not offer, must load as a type that it does offer.
[Category("saves")][Category("settings")]
public class JoystickTypeRepairTests
{
    private string dir;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "JoystickTypeRepairTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(dir, true);
    }

    [Test]
    public void GameSettings_FixedJoystickInTheFile_LoadsAsATypeThatSettingsOffers()
    {
        string path = Path.Combine(dir, "gameSettings.json");
        File.WriteAllText(path, "{\"joystickType\":0,\"JoystickSpeed\":12.0,\"SpawnRate\":2.5,\"WorldScale\":2.0}");

        GameSettings loaded = SaveManager.LoadFile<GameSettings>(path);

        Assert.That(loaded.joystickType, Is.EqualTo(JoystickType.Floating).Or.EqualTo(JoystickType.Dynamic),
            "The game uses a joystick type that Settings cannot show");
        Assert.AreEqual(12f, loaded.JoystickSpeed);
        Assert.AreEqual(2.5f, loaded.SpawnRate);
        Assert.AreEqual(2f, loaded.WorldScale);
    }
}
