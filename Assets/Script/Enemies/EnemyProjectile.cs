using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyProjectile : MonoBehaviour
{
    int damage;

    public void Launch(float speed, int hitDamage, float lifeTime)
    {
        damage = hitDamage;
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearVelocity = transform.forward * speed;
        PrefabPool.DespawnAfter(gameObject, lifeTime);
    }

    void OnTriggerEnter(Collider c)
    {
        if (c.isTrigger) return;
        if (c.GetComponentInParent<EnemyHealth>() != null) return;

        Health h = c.GetComponentInParent<Health>();
        if (h != null) h.TakeDamage(damage);
        else Fx.Burst(FxEvent.Impact, transform.position);
        PrefabPool.Despawn(gameObject);
    }
}
