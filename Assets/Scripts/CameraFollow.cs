using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;

    // boundaries positions of the camera movment
    private float leftX;
    private float topY;
    private float rightX;
    private float bottomY;

    private void Start()
    {
        // Boundaries already applies the World Scale in Awake, so no extra multiplication here
        Boundaries boundaries = Boundaries.Instance;
        leftX = boundaries.LeftX;
        topY = boundaries.TopY;
        rightX = boundaries.RightX;
        bottomY = boundaries.BottomY;

        // Calculate the screen's width and height in world units
        float cameraHeight = Camera.main.orthographicSize;
        float cameraWidth = Camera.main.aspect * cameraHeight;

        // aduject scence boundaries' positions with an offset that is the camera size
        leftX += (cameraWidth);
        rightX -= (cameraWidth);
        topY -= (cameraHeight);
        bottomY += (cameraHeight);
    }

    // LateUpdate runs after every Update, so the target has already moved this frame and the camera never lags behind
    void LateUpdate()
    {
        if (GameManager.Instance.gameSettings.WorldScale > 1)
        {
            Vector3 targetPosition = target.position;

            float clampedX = Mathf.Clamp(targetPosition.x, leftX, rightX);
            float clampedY = Mathf.Clamp(targetPosition.y, bottomY, topY);

            transform.position = new Vector3(clampedX, clampedY, transform.position.z);
        }
    }
}