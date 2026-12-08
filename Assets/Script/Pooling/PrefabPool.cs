using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

// One ObjectPool per prefab. Spawn() reuses an inactive copy, creates one only if none is left.
// Despawn() switches it off and gives it back: never Destroy() a pooled object.
// Pools belong to the current scene: the scene's "[Pools]" holder disappears on scene load,
// and the next Spawn starts fresh pools.
public static class PrefabPool
{
    public const int DEFAULT_CAPACITY = 20;
    public const int MAX_SIZE = 100;

    static readonly Dictionary<GameObject, ObjectPool<PooledObject>> pools = new Dictionary<GameObject, ObjectPool<PooledObject>>();
    static Transform holder;

    public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        if (prefab == null) return null;
        PooledObject item = GetPool(prefab.gameObject).Get();
        item.transform.SetParent(null, false);
        item.transform.SetPositionAndRotation(position, rotation);
        item.Activate();
        return item.GetComponent<T>();
    }

    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;
        return Spawn(prefab.transform, position, rotation).gameObject;
    }

    // Pooled → back to its pool. Not pooled (old scenes that still Instantiate) → Destroy.
    public static void Despawn(GameObject obj)
    {
        if (obj == null) return;
        PooledObject pooled = obj.GetComponent<PooledObject>();
        if (pooled != null) pooled.Release();
        else Object.Destroy(obj);
    }

    public static void DespawnAfter(GameObject obj, float seconds)
    {
        if (obj == null) return;
        PooledObject pooled = obj.GetComponent<PooledObject>();
        if (pooled != null) pooled.ReleaseAfter(seconds);
        else Object.Destroy(obj, seconds);
    }

    // For the Profiler video / tests: how many copies exist and how many are in use.
    public static int CountAll(GameObject prefab) => pools.TryGetValue(prefab, out var p) ? p.CountAll : 0;
    public static int CountActive(GameObject prefab) => pools.TryGetValue(prefab, out var p) ? p.CountActive : 0;

    static ObjectPool<PooledObject> GetPool(GameObject prefab)
    {
        EnsureHolder();
        if (pools.TryGetValue(prefab, out ObjectPool<PooledObject> pool)) return pool;

        ObjectPool<PooledObject> created = null;
        created = new ObjectPool<PooledObject>(
            createFunc: () => Create(prefab, created),
            actionOnGet: null,                                   // Spawn() places it first, then activates
            actionOnRelease: item => item.Deactivate(holder),
            actionOnDestroy: item => { if (item != null) Object.Destroy(item.gameObject); },   // only when the pool is full
            collectionCheck: true, defaultCapacity: DEFAULT_CAPACITY, maxSize: MAX_SIZE);
        pools.Add(prefab, created);
        return created;
    }

    static PooledObject Create(GameObject prefab, ObjectPool<PooledObject> pool)
    {
        // Instantiate under the inactive holder: OnEnable must not run before PooledObject exists.
        GameObject copy = Object.Instantiate(prefab, holder);
        copy.name = prefab.name;
        copy.SetActive(false);
        PooledObject pooled = copy.AddComponent<PooledObject>();
        pooled.Pool = pool;
        return pooled;
    }

    static void EnsureHolder()
    {
        if (holder != null) return;
        pools.Clear();   // the old scene's copies are gone together with its holder
        GameObject go = new GameObject("[Pools]");
        go.SetActive(false);
        holder = go.transform;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        pools.Clear();
        holder = null;
    }
}
