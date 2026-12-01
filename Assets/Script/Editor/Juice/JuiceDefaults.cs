using UnityEngine;

public static class JuiceDefaults
{
    static readonly Color SPARK_A = new Color(1f, 0.85f, 0.35f);
    static readonly Color SPARK_B = new Color(1f, 0.5f, 0.15f);
    static readonly Color DUST_A = new Color(0.82f, 0.74f, 0.58f, 0.8f);
    static readonly Color DUST_B = new Color(0.65f, 0.58f, 0.45f, 0.6f);
    static readonly Color GOLD_A = new Color(1f, 0.92f, 0.3f);
    static readonly Color GOLD_B = new Color(1f, 1f, 0.75f);

    public static BurstStyle[] Bursts() => new[]
    {
        Make(FxEvent.Hit,        SPARK_A,                          SPARK_B,                          10, 2f, 5f,    0.04f, 0.09f,  0.12f, 0.25f,  0.5f,  0f, 0.05f),
        Make(FxEvent.Impact,     new Color(0.7f, 0.7f, 0.65f, 0.7f), new Color(0.5f, 0.5f, 0.45f, 0.5f), 6, 0.5f, 1.5f, 0.06f, 0.12f, 0.2f, 0.35f,   0.3f,  0f, 0.05f),
        Make(FxEvent.Muzzle,     new Color(1f, 0.95f, 0.6f),       SPARK_B,                          4, 0.5f, 2f,   0.08f, 0.14f,  0.04f, 0.07f,  0f,    0f, 0.02f),
        Make(FxEvent.EnemyDeath, new Color(0.9f, 0.25f, 0.15f),    DUST_A,                           28, 2f, 6f,    0.10f, 0.25f,  0.4f, 0.75f,   1f,    0f, 0.4f),
        Make(FxEvent.PlayerHurt, new Color(1f, 0.2f, 0.2f),        new Color(0.6f, 0.05f, 0.05f),    14, 2f, 4f,    0.06f, 0.12f,  0.2f, 0.4f,    0.8f,  0f, 0.3f),
        Make(FxEvent.Pickup,     GOLD_A,                           GOLD_B,                           16, 1.5f, 3.5f, 0.06f, 0.12f, 0.3f, 0.55f,   0f,   35f, 0.2f),
        Make(FxEvent.Heal,       new Color(0.4f, 1f, 0.5f),        new Color(0.8f, 1f, 0.85f),       18, 1f, 2f,    0.08f, 0.14f,  0.5f, 0.8f,   -0.3f, 25f, 0.4f),
        Make(FxEvent.JumpDust,   DUST_A,                           DUST_B,                           8, 0.8f, 1.6f, 0.12f, 0.22f,  0.25f, 0.45f,  0f,   80f, 0.2f),
        Make(FxEvent.Land,       DUST_A,                           DUST_B,                           14, 1.5f, 3f,  0.15f, 0.30f,  0.3f, 0.5f,    0f,   85f, 0.3f),
        Make(FxEvent.Explosion,  new Color(1f, 0.55f, 0.1f),       new Color(0.3f, 0.25f, 0.2f, 0.8f), 30, 3f, 8f,  0.2f, 0.45f,   0.4f, 0.8f,    0.5f,  0f, 0.3f),
        Make(FxEvent.Win,        new Color(1f, 0.85f, 0.2f),       new Color(0.3f, 0.9f, 1f),        60, 4f, 8f,    0.08f, 0.16f,  1.2f, 2f,      1f,   30f, 0.3f),
    };

    static BurstStyle Make(FxEvent id, Color a, Color b, int count, float speedMin, float speedMax,
                           float sizeMin, float sizeMax, float lifeMin, float lifeMax, float gravity, float cone, float radius)
    {
        return new BurstStyle
        {
            id = id, colorA = a, colorB = b, count = count,
            speed = new Vector2(speedMin, speedMax), size = new Vector2(sizeMin, sizeMax),
            lifetime = new Vector2(lifeMin, lifeMax), gravity = gravity, coneAngle = cone, shapeRadius = radius,
        };
    }
}
