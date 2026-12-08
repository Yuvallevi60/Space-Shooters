using UnityEngine;

// Creates the persistent managers once per run, before the first scene loads,
// so every scene (including PlayScene started directly in the Editor) finds them.
public static class ManagersBootstrap
{
    // Assets/Resources/Managers.prefab
    private const string PrefabPath = "Managers";
    private const int MobileTargetFrameRate = 60;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateManagers()
    {
        // Unity defaults to 30 FPS on mobile; ask for 60. Not set on WebGL (the browser paces frames),
        // desktop or in the Editor, where isMobilePlatform is false.
        if (Application.isMobilePlatform)
        {
            Application.targetFrameRate = MobileTargetFrameRate;
        }

        GameObject prefab = Resources.Load<GameObject>(PrefabPath);
        if (prefab == null)
        {
            Debug.LogError($"ManagersBootstrap: prefab 'Resources/{PrefabPath}' not found, the game can't run without the managers.");
            return;
        }

        GameObject managers = Object.Instantiate(prefab);
        managers.name = "Managers";
        // Only a root object can be kept across scenes; the managers are its children
        Object.DontDestroyOnLoad(managers);
    }
}
