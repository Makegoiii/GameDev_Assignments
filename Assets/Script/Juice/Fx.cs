using UnityEngine;

public static class Fx
{
    static FxManager M => FxManager.Instance;

    public static bool IsOn => M != null && M.IsOn;
    public static FxSettings Settings => M != null ? M.Settings : null;

    public static void Burst(FxEvent id, Vector3 position)
    {
        if (IsOn) M.Burst(id, position);
    }

    public static void Shake(float trauma)
    {
        if (IsOn) M.Shake.Add(trauma);
    }

    public static void HitStop(float seconds)
    {
        if (IsOn) M.Stop.Request(seconds);
    }

    public static void EnemyHit(Vector3 point)
    {
        if (!IsOn) return;
        Burst(FxEvent.Hit, point);
        Shake(Settings.shakeOnHit);
        HitStop(Settings.hitStopOnHit);
    }

    public static void EnemyKilled(Vector3 position)
    {
        if (!IsOn) return;
        Burst(FxEvent.EnemyDeath, position);
        Shake(Settings.shakeOnKill);
        HitStop(Settings.hitStopOnKill);
    }

    public static void PlayerHurt(Vector3 position)
    {
        if (!IsOn) return;
        Burst(FxEvent.PlayerHurt, position);
        Shake(Settings.shakeOnHurt);
        HitStop(Settings.hitStopOnHurt);
    }

    public static void Landed(Vector3 feet, float fallSpeed)
    {
        if (!IsOn || fallSpeed < Settings.landMinFallSpeed) return;
        Burst(FxEvent.Land, feet);
        if (fallSpeed >= Settings.hardLandingFallSpeed) Shake(Settings.shakeOnHardLanding);
    }

    public static void Explosion(Vector3 position)
    {
        if (!IsOn) return;
        Burst(FxEvent.Explosion, position);
        Shake(Settings.shakeOnExplosion);
    }
}
