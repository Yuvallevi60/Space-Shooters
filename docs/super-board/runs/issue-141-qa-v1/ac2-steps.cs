// AC2: a shield hit that does not break it, then freezes the game, for super-board-unity-capture.py.
UnityEngine.Object.FindFirstObjectByType<SpawnManager>().CancelInvoke();
foreach (var enemy in UnityEngine.Object.FindObjectsByType<Enemy>(UnityEngine.FindObjectsSortMode.None))
    UnityEngine.Object.DestroyImmediate(enemy.gameObject);
Player.Instance.ActivateShield();
UnityEngine.Object.FindFirstObjectByType<PlayerShield>().TakeDamage(1f);
UnityEngine.Time.timeScale = 0;
var bar = UnityEngine.GameObject.Find("Shield Health Bar").GetComponent<HealthBar>();
return "shield bar " + bar.slider.value + "/" + bar.slider.maxValue;
