using UnityEngine;

public class Fireball : Hazard
{
    protected override void OnEnable()
    {
        base.OnEnable();
        GetComponent<Rigidbody>().linearVelocity = transform.forward * GameConfig.Instance.boss.fireballSpeed;
    }

    void OnTriggerEnter(Collider c)
    {
        if (c.isTrigger || c.GetComponentInParent<Boss>()) return;

        Health h = c.GetComponentInParent<Health>();
        if (h != null) OnHitPlayer(h);
        PrefabPool.Despawn(gameObject);
    }

    protected override void OnHitPlayer(Health player) => player.TakeDamage(GameConfig.Instance.boss.fireballDamage);
}
