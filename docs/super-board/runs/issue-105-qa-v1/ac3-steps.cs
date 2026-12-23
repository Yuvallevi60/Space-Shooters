// Kills a Chicken, an Owl and a Seagull and lets an Enemy Laser Shot hit, through the real prefabs,
// then freezes the effects 0.15 s in, for super-board-unity-capture.py. Saves are in a temporary folder.
UnityEngine.Time.timeScale = 0;
var cam = UnityEngine.Camera.main;
var log = new System.Collections.Generic.List<string>();
string[] names = { "Chicken", "Owl", "Seagull" };
for (int i = 0; i < names.Length; i++)
{
    var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/Prefabs/Enemies/" + names[i] + ".prefab");
    UnityEngine.Vector3 pos = cam.ViewportToWorldPoint(new UnityEngine.Vector3(0.3f + 0.2f * i, 0.6f, 0));
    pos.z = 0;
    var enemy = UnityEngine.Object.Instantiate(prefab, pos, UnityEngine.Quaternion.identity);
    enemy.GetComponent<Enemy>().TakeDamage(9999);
}
var shotPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/Prefabs/Shots/Enemy Laser Shot.prefab");
UnityEngine.Vector3 shotPos = cam.ViewportToWorldPoint(new UnityEngine.Vector3(0.5f, 0.35f, 0));
shotPos.z = 0;
var shot = UnityEngine.Object.Instantiate(shotPrefab, shotPos, UnityEngine.Quaternion.identity);
var shield = new UnityEngine.GameObject("QA target") { tag = "PlayerShield" };
var hit = typeof(EnemyShotController).GetMethod("OnTriggerEnter2D", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
hit.Invoke(shot.GetComponent<EnemyShotController>(), new object[] { shield.AddComponent<UnityEngine.BoxCollider2D>() });
foreach (var ps in UnityEngine.Object.FindObjectsByType<UnityEngine.ParticleSystem>(UnityEngine.FindObjectsSortMode.None))
{
    if (!ps.name.StartsWith("ExplosionEffect") && !ps.name.StartsWith("PlayerHitEffect")) continue;
    ps.Simulate(0.15f, true, true);
    log.Add(ps.name + " particles=" + ps.particleCount);
}
return string.Join("; ", log);
