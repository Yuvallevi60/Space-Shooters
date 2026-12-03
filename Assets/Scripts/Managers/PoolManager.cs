using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

// Reuses short-lived objects (shots, effects, popups) instead of Instantiate/Destroy for each one.
// Lives in PlayScene only, so its pools die with the scene and nothing carries over between games.
public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 100;

    // One pool per prefab, created the first time that prefab is spawned
    private readonly Dictionary<GameObject, ObjectPool<PooledObject>> pools = new();

    // Inactive parent for new instances, so their Awake/OnEnable don't run before they're positioned
    private Transform inactiveRoot;

    private void Awake()
    {
        Instance = this;

        inactiveRoot = new GameObject("Inactive Pool Root").transform;
        inactiveRoot.SetParent(transform, false);
        inactiveRoot.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // Use instead of Instantiate for pooled objects; pair with PooledObject.Despawn
    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        // No manager (e.g. a scene without one): behave like before, Despawn will Destroy it
        if (Instance == null)
            return Instantiate(prefab, position, rotation);

        PooledObject pooled = Instance.GetPool(prefab).Get();
        pooled.transform.SetPositionAndRotation(position, rotation);
        pooled.gameObject.SetActive(true); // OnEnable runs here, already in place
        return pooled.gameObject;
    }

    // For prefab fields typed as a component (e.g. ParticleSystem)
    public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        return Spawn(prefab.gameObject, position, rotation).GetComponent<T>();
    }

    private ObjectPool<PooledObject> GetPool(GameObject prefab)
    {
        if (pools.TryGetValue(prefab, out ObjectPool<PooledObject> pool))
            return pool;

        pool = new ObjectPool<PooledObject>(
            createFunc: () =>
            {
                GameObject obj = Instantiate(prefab, inactiveRoot, false);
                obj.SetActive(false); // Activated in Spawn, after it's positioned
                obj.transform.SetParent(null, false); // Back to the scene root, still in PlayScene
                PooledObject pooled = obj.AddComponent<PooledObject>();
                pooled.SetPool(pools[prefab]);
                return pooled;
            },
            actionOnGet: pooled => pooled.MarkTaken(),
            actionOnRelease: pooled =>
            {
                // Can be gone while PlayScene unloads
                if (pooled != null)
                    pooled.gameObject.SetActive(false);
            },
            actionOnDestroy: pooled =>
            {
                if (pooled != null)
                    Destroy(pooled.gameObject);
            },
            defaultCapacity: defaultCapacity,
            maxSize: maxSize);

        pools.Add(prefab, pool);
        return pool;
    }
}
