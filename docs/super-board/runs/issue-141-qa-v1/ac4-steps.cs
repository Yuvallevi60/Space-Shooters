// AC4: a hit without a shield, then freezes the game, for super-board-unity-capture.py.
UnityEngine.Object.FindFirstObjectByType<SpawnManager>().CancelInvoke();
foreach (var enemy in UnityEngine.Object.FindObjectsByType<Enemy>(UnityEngine.FindObjectsSortMode.None))
    UnityEngine.Object.DestroyImmediate(enemy.gameObject);
Player.Instance.TakeDamage(3f);
UnityEngine.Time.timeScale = 0;
var bar = UnityEngine.GameObject.Find("Health Bar").GetComponent<HealthBar>();
return "health bar " + bar.slider.value + "/" + bar.slider.maxValue;
