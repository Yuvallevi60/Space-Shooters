using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boundaries : MonoBehaviour
{
    // Single scene instance; other scripts read the edges from here instead of GameObject.Find
    public static Boundaries Instance { get; private set; }

    private Transform left, top, right, bottom;

    // World-space edges (already include the World Scale)
    public float LeftX => left.position.x;
    public float TopY => top.position.y;
    public float RightX => right.position.x;
    public float BottomY => bottom.position.y;

    // Awake runs before every Start, so readers always get the scaled values
    private void Awake()
    {
        Instance = this;
        transform.localScale = Vector3.one * GameManager.Instance.gameSettings.WorldScale;

        left = transform.Find("Left");
        top = transform.Find("Top");
        right = transform.Find("Right");
        bottom = transform.Find("Bottom");

        // The sides follow the screen: at World Scale 1 the play area is as wide as the camera's view.
        // Read only here, so a window resized during a game counts from the next game.
        Camera mainCamera = Camera.main;
        float halfWidth = mainCamera.orthographicSize * mainCamera.aspect;
        left.localPosition = Vector3.left * halfWidth;
        right.localPosition = Vector3.right * halfWidth;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
