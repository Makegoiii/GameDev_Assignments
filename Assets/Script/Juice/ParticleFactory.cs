using UnityEngine;

public static class ParticleFactory
{
    const int MAX_BURSTS_ALIVE = 6;
    const float END_SIZE = 0.2f;
    const float CONE_UP = -90f;

    public static ParticleSystem Create(BurstStyle style, Material material, Transform parent)
    {
        GameObject go = new GameObject("Fx_" + style.id);
        go.transform.SetParent(parent, false);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        SetupMain(ps, style);
        ParticleSystem.EmissionModule emission = ps.emission;
        emission.enabled = false;
        SetupShape(ps, style);
        SetupFade(ps);

        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = material;
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        ps.Play();
        return ps;
    }

    public static void Emit(ParticleSystem ps, BurstStyle style, Vector3 position)
    {
        if (ps == null) return;
        ParticleSystem.EmitParams p = new ParticleSystem.EmitParams
        {
            position = position,
            applyShapeToPosition = true,
        };
        ps.Emit(p, style.count);
    }

    static void SetupMain(ParticleSystem ps, BurstStyle style)
    {
        ParticleSystem.MainModule main = ps.main;
        main.playOnAwake = false;
        main.loop = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSpeed = new ParticleSystem.MinMaxCurve(style.speed.x, style.speed.y);
        main.startSize = new ParticleSystem.MinMaxCurve(style.size.x, style.size.y);
        main.startLifetime = new ParticleSystem.MinMaxCurve(style.lifetime.x, style.lifetime.y);
        main.startColor = new ParticleSystem.MinMaxGradient(style.colorA, style.colorB);
        main.gravityModifier = style.gravity;
        main.maxParticles = style.count * MAX_BURSTS_ALIVE;
    }

    static void SetupShape(ParticleSystem ps, BurstStyle style)
    {
        ParticleSystem.ShapeModule shape = ps.shape;
        shape.enabled = true;
        shape.radius = style.shapeRadius;
        if (style.coneAngle > 0f)
        {
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = style.coneAngle;
            shape.rotation = new Vector3(CONE_UP, 0f, 0f);
        }
        else
        {
            shape.shapeType = ParticleSystemShapeType.Sphere;
        }
    }

    static void SetupFade(ParticleSystem ps)
    {
        ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
        col.color = fade;

        ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, END_SIZE));
    }

    public static Texture2D MakeSoftDot(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "FxSoftDot", wrapMode = TextureWrapMode.Clamp };
        float half = (size - 1) * 0.5f;
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Sqrt((x - half) * (x - half) + (y - half) * (y - half)) / half;
                float a = Mathf.Clamp01(1f - d);
                pixels[y * size + x] = new Color(1f, 1f, 1f, a * a);
            }
        tex.SetPixels(pixels);
        tex.Apply(false, true);
        return tex;
    }
}
