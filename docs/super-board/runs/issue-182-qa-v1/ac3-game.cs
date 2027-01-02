// A started game: reports the time since the scene loaded, the enemies so far and the interval, then freezes the game.
var spawner = UnityEngine.Object.FindFirstObjectByType<SpawnManager>();
var interval = typeof(SpawnManager).GetField("spawnInterval", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(spawner);
UnityEngine.Time.timeScale = 0;
return "t=" + UnityEngine.Time.timeSinceLevelLoad + " enemies=" + UnityEngine.Object.FindObjectsByType<Enemy>(UnityEngine.FindObjectsSortMode.None).Length + " interval=" + interval;
