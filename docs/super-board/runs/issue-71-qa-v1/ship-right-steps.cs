// AC1, AC3, AC4: push the ship past the right edge; the game puts it back inside.
// Writes measured.txt in the capture's temp save folder: the edges and how far to the side the live stars reach.
// Enemies on screen are removed and the shield is on, so the run does not end before the capture.
foreach (var d in UnityEngine.Object.FindObjectsByType<DestroyOutOfBoundaries>(UnityEngine.FindObjectsSortMode.None))
    if (d.gameObject != Player.Instance.gameObject) UnityEngine.Object.Destroy(d.gameObject);
Player.Instance.ActivateShield();
Player.Instance.transform.position = new UnityEngine.Vector3(1000f, 0f, 0f);

var cam = UnityEngine.Camera.main;
var stars = UnityEngine.Object.FindFirstObjectByType<StarsBackground>().GetComponent<UnityEngine.ParticleSystem>();
var p = new UnityEngine.ParticleSystem.Particle[stars.main.maxParticles];
int n = stars.GetParticles(p);
float min = 0, max = 0; int strip = 0;
for (int i = 0; i < n; i++)
{
    float x = stars.main.simulationSpace == UnityEngine.ParticleSystemSimulationSpace.World
        ? p[i].position.x : stars.transform.TransformPoint(p[i].position).x;
    min = UnityEngine.Mathf.Min(min, x); max = UnityEngine.Mathf.Max(max, x);
    if (UnityEngine.Mathf.Abs(x) > 8.9f) strip++;
}
string line = $"screen={UnityEngine.Screen.width}x{UnityEngine.Screen.height} aspect={cam.aspect} viewHalf={cam.orthographicSize * cam.aspect} left={Boundaries.Instance.LeftX} right={Boundaries.Instance.RightX} top={Boundaries.Instance.TopY} bottom={Boundaries.Instance.BottomY} stars={n} starMinX={min} starMaxX={max} starsBeyond8.9={strip}";
System.IO.File.AppendAllText(System.IO.Path.Combine(SaveManager.SaveFolder, "measured.txt"), "ship-right " + line + "\n");
return line;
