using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float SpeedByKeyboard;
    private float SpeedByVirtualStick;

    [SerializeField] private GameObject ShotPrefab;
    private ObjectPool<PooledObject> shotPool; // Reused shots instead of Instantiate/Destroy per shot

    public VariableJoystick joystick;

    void Awake()
    {
        shotPool = new ObjectPool<PooledObject>(
            createFunc: () =>
            {
                GameObject shot = Instantiate(ShotPrefab);
                shot.SetActive(false); // Activated in Shoot, after it's positioned
                PooledObject pooled = shot.AddComponent<PooledObject>();
                pooled.SetPool(shotPool);
                return pooled;
            },
            actionOnGet: shot => shot.MarkTaken(),
            actionOnRelease: shot => shot.gameObject.SetActive(false),
            actionOnDestroy: shot => Destroy(shot.gameObject),
            defaultCapacity: 20,
            maxSize: 50);
    }

    void Start()
    {
        // Set Joystick Properties
        SpeedByVirtualStick = GameManager.Instance.gameSettings.JoystickSpeed;
        joystick.SetMode(GameManager.Instance.gameSettings.joystickType);
    }

    void Update()
    {
        if (GameManager.Instance.CanPlayerAct)
        {
            MoveByKeyboard();
            MoveByVirtualJoystick();

            // handle shooting
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Shoot();
            }
        }
    }

    public void Shoot()
    {
        if (GameManager.Instance.CanPlayerAct)
        {
            Vector2 shotPosition = new(transform.position.x, transform.position.y + 1);
            PooledObject shot = shotPool.Get();
            shot.transform.SetPositionAndRotation(shotPosition, ShotPrefab.transform.rotation);
            shot.gameObject.SetActive(true); // OnEnable runs here, already in place
        }
    }

    private void MoveByKeyboard()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float newXPos = transform.position.x + horizontalInput * SpeedByKeyboard * Time.deltaTime;

        float verticalInput = Input.GetAxis("Vertical");
        float newYPos = transform.position.y + verticalInput * SpeedByKeyboard * Time.deltaTime;

        transform.position = new Vector2(newXPos, newYPos);
    }

    private void MoveByVirtualJoystick()
    {
        Vector2 direction = Vector2.up * joystick.Vertical + Vector2.right * joystick.Horizontal;

        transform.Translate(SpeedByVirtualStick * Time.deltaTime * direction);
    }

}
