using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Prefabs, scenes and saves store a field under its name in the code. Renaming the field in the code
// alone silently drops the stored value, so these tests read the values through the assets (#105).
public class SerializedNamesTests
{
    private const string ExplosionEffect = "Assets/Prefabs/Effects/ExplosionEffect.prefab";
    private const string PlayerHitEffect = "Assets/Prefabs/Effects/PlayerHitEffect.prefab";

    private static SerializedProperty Property(Object target, string name)
    {
        SerializedProperty property = new SerializedObject(target).FindProperty(name);
        Assert.IsNotNull(property, $"{target.GetType().Name} has no serialized field '{name}'");
        return property;
    }

    private static T LoadPrefab<T>(string path) where T : Component
    {
        T component = AssetDatabase.LoadAssetAtPath<T>(path);
        Assert.IsNotNull(component, $"No {typeof(T).Name} on {path}");
        return component;
    }

    private static void AssertReferencesParticles(Object target, string field, string effectPath)
    {
        Object effect = Property(target, field).objectReferenceValue;
        Assert.IsInstanceOf<ParticleSystem>(effect);
        Assert.AreEqual(effectPath, AssetDatabase.GetAssetPath(effect));
    }

    [Test]
    [Category("saves")]
    public void PlayerStats_AutoHealPercent_IsSavedUnderItsNameAndLoadedBack()
    {
        string dir = Path.Combine(Path.GetTempPath(), "SerializedNamesTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            string path = Path.Combine(dir, "progress.json");
            var stats = new PlayerStats();
            JsonUtility.FromJsonOverwrite("{\"AutoHealPercent\":2}", stats);

            SaveManager.SaveFile(new Progress { playerStats = stats }, path);
            StringAssert.Contains("\"AutoHealPercent\":2.0", File.ReadAllText(path));

            PlayerStats loaded = SaveManager.LoadFile<Progress>(path).playerStats;
            StringAssert.Contains("\"AutoHealPercent\":2.0", JsonUtility.ToJson(loaded));
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    [TestCase("Chicken")]
    [TestCase("Owl")]
    [TestCase("Seagull")]
    [Category("combat")]
    public void EnemyPrefab_ReferencesTheExplosionEffect(string enemy)
    {
        AssertReferencesParticles(LoadPrefab<Enemy>($"Assets/Prefabs/Enemies/{enemy}.prefab"), "ExplosionEffect", ExplosionEffect);
    }

    [Test]
    [Category("combat")]
    public void EnemyLaserShotPrefab_ReferencesTheHitExplosionEffect()
    {
        AssertReferencesParticles(LoadPrefab<EnemyShotController>("Assets/Prefabs/Shots/Enemy Laser Shot.prefab"), "HitExplosionEffect", PlayerHitEffect);
    }

    [Test]
    [Category("combat")]
    public void LaserShotPrefab_KeepsItsStrength()
    {
        var shot = LoadPrefab<ShotController>("Assets/Prefabs/Shots/Laser Shot.prefab");

        Assert.AreEqual(5f, Property(shot, "strength").floatValue);
        Assert.AreEqual(5f, shot.Strength);
    }

    [Test]
    [Category("upgrades")]
    public void MainMenu_UpgradesMenu_ReferencesTheUpgradeTemplate()
    {
        // A preview scene leaves the scene open in the Editor alone
        Scene scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/MainMenu.unity");
        try
        {
            UpgradesMenu menu = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<UpgradesMenu>(true)).Single();

            Object template = Property(menu, "updateTemplate").objectReferenceValue;
            Assert.IsInstanceOf<Transform>(template);
            Assert.AreEqual("Upgrade Template", template.name);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }
}
