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
        // Unity defaults to 30 FPS on mobile; ask for 60. Gated on the build target, not
        // Application.isMobilePlatform, which is also true for WebGL in a mobile browser
        // (the browser paces frames there). Desktop and the Editor are left alone.
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        Application.targetFrameRate = MobileTargetFrameRate;
#endif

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
