using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;

// The shield bar only shows health: a finger that lands on it still steers the ship
[Category("menus")]
public class ShieldBarTouchTests : PlaySceneTest
{
    private const float SteerTime = 0.3f;

    private float shipMoved;
    private float shownOnPress;

    [UnityTest]
    public IEnumerator Drag_ThatStartsOnTheShieldBar_SteersTheShipAndLeavesTheBarAlone()
    {
        CreateManagers();
        yield return StartGame();
        yield return RemoveEnemies(); // A hit on the shield would also change the bar

        // Without a shield its bar is off, so it is the only inactive one
        HealthBar shieldBar = Object.FindObjectsByType<HealthBar>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Single(bar => !bar.gameObject.activeInHierarchy);

        yield return DragRightFrom(shieldBar);
        Assert.Greater(shipMoved, 0f, "Setup: without a shield, this same drag steers the ship");

        Player.Instance.ActivateShield();
        yield return null;
        Assert.IsTrue(shieldBar.gameObject.activeInHierarchy, "Setup: the shield shows its bar");
        float shownBefore = shieldBar.slider.value;

        yield return DragRightFrom(shieldBar);
        string result = $"On the press the bar went from {shownBefore} to {shownOnPress}; the drag moved the ship {shipMoved}";
        Assert.AreEqual(shownBefore, shownOnPress, "The shield was not hit, so its bar must not change. " + result);
        Assert.Greater(shipMoved, 0f, "The ship must follow the drag to the right. " + result);
    }

    [UnityTest]
    public IEnumerator HealthBars_TakeNoTouch()
    {
        CreateManagers();
        yield return StartGame();

        foreach (string barName in new[] { "Health Bar", "Shield Health Bar" })
        {
            HealthBar bar = FindBar(barName);
            Assert.IsFalse(bar.slider.interactable, barName + ": Interactable must be off");
            Assert.IsFalse(bar.fill.raycastTarget, barName + ": Raycast Target of its Fill must be off");
        }
    }

    [UnityTest]
    public IEnumerator Damage_OnTheShield_LowersItsBar()
    {
        CreateManagers();
        yield return StartGame();
        yield return RemoveEnemies();

        Player.Instance.ActivateShield();
        HealthBar shieldBar = FindBar("Shield Health Bar");
        float shownBefore = shieldBar.slider.value;

        Object.FindFirstObjectByType<PlayerShield>().TakeDamage(1f);

        Assert.IsTrue(shieldBar.gameObject.activeInHierarchy, "Setup: this damage does not break the shield");
        Assert.AreEqual(shownBefore - 1f, shieldBar.slider.value);
    }

    [UnityTest]
    public IEnumerator Damage_WithoutAShield_LowersTheHealthBar()
    {
        CreateManagers();
        yield return StartGame();
        yield return RemoveEnemies();

        HealthBar healthBar = FindBar("Health Bar");
        float shownBefore = healthBar.slider.value;

        Player.Instance.TakeDamage(1f);

        Assert.AreEqual(shownBefore - 1f, healthBar.slider.value);
    }

    // Also finds a bar that is off, as the shield bar is without a shield
    private static HealthBar FindBar(string barName) =>
        Object.FindObjectsByType<HealthBar>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Single(bar => bar.name == barName);

    // Presses a quarter along the bar's place on the screen, drags to the right and lets go
    private IEnumerator DragRightFrom(HealthBar bar)
    {
        float shipBefore = Player.Instance.transform.position.x;

        PointerEventData finger = PressOn((RectTransform)bar.transform, 0.25f);
        shownOnPress = bar.slider.value;
        DragTo(finger, finger.position + Vector2.right * Screen.width * 0.2f);
        yield return new WaitForSeconds(SteerTime);

        ExecuteEvents.Execute(finger.pointerPress, finger, ExecuteEvents.pointerUpHandler);
        shipMoved = Player.Instance.transform.position.x - shipBefore;
    }

    // Presses what the player would press there: the top object under the point, as the input module does
    private static PointerEventData PressOn(RectTransform place, float partOfWidth)
    {
        Rect rect = place.rect;
        Vector3 local = new(Mathf.Lerp(rect.xMin, rect.xMax, partOfWidth), rect.center.y);
        PointerEventData finger = new(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left,
            // The canvas is an overlay, so its world positions are screen positions
            position = place.TransformPoint(local)
        };
        finger.pressPosition = finger.position;

        List<RaycastResult> hits = new();
        EventSystem.current.RaycastAll(finger, hits);
        Assert.IsNotEmpty(hits, "Setup: something on the screen takes the press");
        finger.pointerCurrentRaycast = finger.pointerPressRaycast = hits[0];

        GameObject target = hits[0].gameObject;
        finger.pointerPress = ExecuteEvents.ExecuteHierarchy(target, finger, ExecuteEvents.pointerDownHandler);
        finger.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(target);
        return finger;
    }

    private static void DragTo(PointerEventData finger, Vector2 position)
    {
        finger.delta = position - finger.position;
        finger.position = position;
        finger.dragging = true;
        ExecuteEvents.Execute(finger.pointerDrag, finger, ExecuteEvents.dragHandler);
    }

    private static IEnumerator RemoveEnemies()
    {
        Object.FindFirstObjectByType<SpawnManager>().CancelInvoke();
        foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            Object.Destroy(enemy.gameObject);
        yield return null;
    }
}
