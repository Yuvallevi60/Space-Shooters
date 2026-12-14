using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    [SerializeField] private GameObject ShotPrefab;
    [SerializeField] private float ShotSpeed;
    [SerializeField] private float shootingInterval;

    private Transform playerTransform;
    private float lastShootTime;
    private bool isReadyToShoot;
    private Collider2D col;

    // Shared buffer for the camera frustum planes, refilled on each check so
    // IsVisibleByCamera() does not allocate a new Plane[6] every frame.
    private static readonly Plane[] frustumPlanes = new Plane[6];


    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    // Start is called before the first frame update
    void Start()
    {
        if (Player.Instance != null)
        {
            playerTransform = Player.Instance.transform;
        }

        lastShootTime = Time.time;
    }

    private void Update()
    {
        if (isReadyToShoot)
        {
            if (IsVisibleByCamera())
            {
                Shoot();
                lastShootTime = Time.time;
                isReadyToShoot = false;
            }
        }
        else if (Time.time - lastShootTime >= shootingInterval)
        {
            isReadyToShoot = true;
        } 
    }

    private void Shoot()
    {
        if (playerTransform != null)
        {           
            Vector2 playerPos = playerTransform.position; 

            GameObject shot = PoolManager.Spawn(ShotPrefab, transform.position, Quaternion.identity);

            // Initialize the shot with the target position and speed
            EnemyShotController shotMover = shot.GetComponent<EnemyShotController>();
            if (shotMover != null)
                shotMover.Initialize(playerPos, ShotSpeed);
        }
    }

    private bool IsVisibleByCamera()
    {
        GeometryUtility.CalculateFrustumPlanes(Camera.main, frustumPlanes);
        var point = col.bounds;
        return GeometryUtility.TestPlanesAABB(frustumPlanes, point);
    }
}
