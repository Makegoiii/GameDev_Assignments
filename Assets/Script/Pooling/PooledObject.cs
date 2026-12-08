using UnityEngine;
using UnityEngine.Pool;

// Added by PrefabPool to every copy it creates. Knows its pool, guards against double release
// and handles "give me back after N seconds" (instead of Destroy(gameObject, N)).
[DisallowMultipleComponent]
public sealed class PooledObject : MonoBehaviour
{
    public ObjectPool<PooledObject> Pool { get; set; }
    public bool IsSpawned { get; private set; }

    float releaseAt = float.PositiveInfinity;
    Rigidbody body;

    void Awake() => body = GetComponent<Rigidbody>();

    public void Activate()
    {
        IsSpawned = true;
        releaseAt = float.PositiveInfinity;   // set before OnEnable, which may call ReleaseAfter
        gameObject.SetActive(true);
    }

    public void ReleaseAfter(float seconds) => releaseAt = Time.time + seconds;

    public void Release()
    {
        if (!IsSpawned) return;   // two hits in one frame must not release twice
        IsSpawned = false;
        releaseAt = float.PositiveInfinity;
        if (Pool != null) Pool.Release(this);
        else Destroy(gameObject);
    }

    public void Deactivate(Transform holder)
    {
        StopBody();
        gameObject.SetActive(false);
        transform.SetParent(holder, false);
    }

    void Update()
    {
        if (Time.time >= releaseAt) Release();
    }

    void StopBody()
    {
        if (body == null || body.isKinematic) return;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }
}
