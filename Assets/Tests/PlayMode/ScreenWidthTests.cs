using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// The play area is as wide as the screen, whatever its ratio (#71)
[Category("screen")]
public class ScreenWidthTests : PlaySceneTest
{
    public enum Ratio { R16x9, R20x9, R16x10 }

    private const float Tolerance = 0.005f;
    private const float HalfHeight = 5f;

    // Enemies spawn at least this far inside the left and right edges
    private const float SpawnMargin = 2f;

    // Further than any edge, so the ship goes as far as the game lets it
    private const float FarAway = 1000f;

    private Ratio ratio;

    [TearDown]
    public void StopListening() => SceneManager.sceneLoaded -= UseRatio;

    [UnityTest]
    public IEnumerator Boundaries_FollowTheScreenWidth_TimesTheWorldScale([Values] Ratio ratio, [Values(1, 2, 3)] int worldScale)
    {
        yield return StartGameAt(ratio, worldScale);

        Boundaries boundaries = Boundaries.Instance;
        Assert.AreEqual(-HalfWidth(ratio) * worldScale, boundaries.LeftX, Tolerance, "Left");
        Assert.AreEqual(HalfWidth(ratio) * worldScale, boundaries.RightX, Tolerance, "Right");
        Assert.AreEqual(HalfHeight * worldScale, boundaries.TopY, Tolerance, "Top");
        Assert.AreEqual(-HalfHeight * worldScale, boundaries.BottomY, Tolerance, "Bottom");
    }

    // The other tests set the ratio on the camera; this one starts the game as a player does
    [UnityTest]
    public IEnumerator Boundaries_OnTheRealScreen_EqualTheCameraView()
    {
        CreateManagers();
        yield return StartGame();

        Assert.AreEqual(View(0, 0).x, Boundaries.Instance.LeftX, Tolerance, "Left");
        Assert.AreEqual(View(1, 1).x, Boundaries.Instance.RightX, Tolerance, "Right");
    }

    [UnityTest]
    public IEnumerator Camera_FollowingTheShipIntoACorner_ShowsNothingOutside([Values] Ratio ratio, [Values(2, 3)] int worldScale)
    {
        yield return StartGameAt(ratio, worldScale);
        Boundaries boundaries = Boundaries.Instance;

        foreach (Vector2 corner in new Vector2[] { new(-1, -1), new(-1, 1), new(1, -1), new(1, 1) })
        {
            yield return MoveShip(corner * FarAway);

            Vector2 min = View(0, 0), max = View(1, 1);
            Assert.GreaterOrEqual(min.x, boundaries.LeftX - Tolerance, $"Left, ship in {corner}");
            Assert.LessOrEqual(max.x, boundaries.RightX + Tolerance, $"Right, ship in {corner}");
            Assert.GreaterOrEqual(min.y, boundaries.BottomY - Tolerance, $"Bottom, ship in {corner}");
            Assert.LessOrEqual(max.y, boundaries.TopY + Tolerance, $"Top, ship in {corner}");
        }
    }

    [Category("player")]
    [UnityTest]
    public IEnumerator Ship_MovedToEitherSide_StopsAtTheScreenEdge([Values] Ratio ratio)
    {
        yield return StartGameAt(ratio);
        SpriteRenderer ship = Player.Instance.GetComponent<SpriteRenderer>();

        yield return MoveShip(Vector2.left * FarAway);
        Assert.AreEqual(View(0, 0).x, ship.bounds.min.x, Tolerance, "Left");

        yield return MoveShip(Vector2.right * FarAway);
        Assert.AreEqual(View(1, 1).x, ship.bounds.max.x, Tolerance, "Right");
    }

    [Category("combat")]
    [UnityTest]
    public IEnumerator Enemies_SpawnUpToTwoUnitsInsideTheScreenEdges([Values] Ratio ratio)
    {
        yield return StartGameAt(ratio);

        Assert.AreEqual(HalfWidth(ratio) - SpawnMargin, Object.FindFirstObjectByType<SpawnManager>().SpawnRangeX, Tolerance);
    }

    [UnityTest]
    public IEnumerator Stars_CoverTheWholePlayArea([Values] Ratio ratio, [Values(1, 2, 3)] int worldScale)
    {
        yield return StartGameAt(ratio, worldScale);

        // The stars come out of a circle; its rim is as far to the side as a star can be
        ParticleSystem stars = Object.FindFirstObjectByType<StarsBackground>().GetComponent<ParticleSystem>();
        float rim = stars.shape.radius;
        float halfWidth = HalfWidth(ratio) * worldScale;
        Assert.LessOrEqual(stars.transform.TransformPoint(Vector3.left * rim).x, -halfWidth + Tolerance, "Left");
        Assert.GreaterOrEqual(stars.transform.TransformPoint(Vector3.right * rim).x, halfWidth - Tolerance, "Right");
    }

    // Half the width a camera of height 10 shows
    private static float HalfWidth(Ratio ratio) => ratio switch
    {
        Ratio.R16x9 => 8.889f,
        Ratio.R20x9 => 11.111f,
        _ => 8f
    };

    private IEnumerator StartGameAt(Ratio ratio, int worldScale = 1)
    {
        WriteSave("gameSettings.json", JsonUtility.ToJson(new GameSettings { WorldScale = worldScale }));
        CreateManagers();

        this.ratio = ratio;
        SceneManager.sceneLoaded += UseRatio;
        yield return StartGame();
    }

    // Runs after every Awake in PlayScene and before any Start. Boundaries has read the real screen by
    // now, so a copy of it wakes up on the test's ratio, and every Start then reads the copy.
    private void UseRatio(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= UseRatio;
        Camera.main.aspect = HalfWidth(ratio) / HalfHeight;

        Boundaries original = Boundaries.Instance;
        Object.Instantiate(original);
        Object.DestroyImmediate(original.gameObject);
    }

    // Two frames: the ship is put back inside in Update, and the camera follows it in LateUpdate
    private static IEnumerator MoveShip(Vector2 position)
    {
        Player.Instance.transform.position = position;
        yield return null;
        yield return null;
    }

    // World position of a point on the screen: (0, 0) is its bottom left corner, (1, 1) its top right
    private static Vector2 View(float x, float y) => Camera.main.ViewportToWorldPoint(new Vector3(x, y));
}
