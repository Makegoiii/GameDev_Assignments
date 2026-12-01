using NUnit.Framework;
using UnityEngine;

public class JuiceTests
{
    const float COOLDOWN = 0.25f;
    const float MAX_LENGTH = 0.15f;

    [Test]
    public void HitStop_EndsAfterDuration()
    {
        HitStopTimer timer = new HitStopTimer(COOLDOWN, MAX_LENGTH);

        bool started = timer.Request(10f, 0.05f);

        Assert.IsTrue(started);
        Assert.IsTrue(timer.IsFrozen(10.04f));
        Assert.IsFalse(timer.IsFrozen(10.05f));
    }

    [Test]
    public void HitStop_NeverLongerThanMaxLength_EvenWhenSpammed()
    {
        const float STEP = 0.01f;
        HitStopTimer timer = new HitStopTimer(COOLDOWN, MAX_LENGTH);
        float frozenRun = 0f;
        float longestRun = 0f;
        bool everUnfrozen = false;

        for (int i = 0; i < 300; i++)
        {
            float now = i * STEP;
            timer.Request(now, 0.09f);
            bool frozen = timer.IsFrozen(now);
            frozenRun = frozen ? frozenRun + STEP : 0f;
            longestRun = Mathf.Max(longestRun, frozenRun);
            everUnfrozen |= !frozen;
        }

        Assert.LessOrEqual(longestRun, MAX_LENGTH + STEP, "spam must not freeze the game");
        Assert.IsTrue(everUnfrozen);
    }

    [Test]
    public void HitStop_CooldownBlocksBackToBackFreezes()
    {
        HitStopTimer timer = new HitStopTimer(COOLDOWN, MAX_LENGTH);
        timer.Request(0f, 0.05f);

        bool tooSoon = timer.Request(0.1f, 0.05f);
        bool later = timer.Request(0.05f + COOLDOWN, 0.05f);

        Assert.IsFalse(tooSoon);
        Assert.IsTrue(later);
    }

    [Test]
    public void HitStop_CancelUnfreezesAtOnce()
    {
        HitStopTimer timer = new HitStopTimer(COOLDOWN, MAX_LENGTH);
        timer.Request(0f, 0.1f);

        timer.Cancel();

        Assert.IsFalse(timer.IsFrozen(0.01f));
    }

    [Test]
    public void HitStop_ZeroDurationDoesNothing()
    {
        HitStopTimer timer = new HitStopTimer(COOLDOWN, MAX_LENGTH);

        Assert.IsFalse(timer.Request(0f, 0f));
        Assert.IsFalse(timer.IsFrozen(0f));
    }

    [Test]
    public void Shake_TraumaIsClampedAndDecaysToZero()
    {
        float trauma = ShakeMath.AddTrauma(0.8f, 0.6f);
        Assert.AreEqual(1f, trauma);

        trauma = ShakeMath.Decay(trauma, 2f, 10f);
        Assert.AreEqual(0f, trauma);
        Assert.AreEqual(0f, ShakeMath.Strength(trauma));
    }

    [Test]
    public void Shake_SmallHitsShakeMuchLessThanBigOnes()
    {
        Assert.Less(ShakeMath.Strength(0.2f), ShakeMath.Strength(0.6f) / 4f);
    }

    [Test]
    public void FxSettings_HasFiveOrMoreParticleEventsAndAMaterial()
    {
        FxSettings fx = GameConfig.Instance.fx;
        Assert.IsNotNull(fx, "Run Tools > Assignment 13 > Build Juice Pass");
        Assert.IsNotNull(fx.particleMaterial);
        Assert.GreaterOrEqual(fx.bursts.Length, 5);
        foreach (FxEvent id in new[] { FxEvent.Hit, FxEvent.Pickup, FxEvent.EnemyDeath, FxEvent.Land, FxEvent.Win })
            Assert.IsNotNull(fx.GetBurst(id), "no particles for " + id);
    }

    [Test]
    public void FxSettings_HitStopIsShortAndNeverZeroTimeScale()
    {
        FxSettings fx = GameConfig.Instance.fx;
        Assert.Greater(fx.hitStopTimeScale, 0f, "timeScale 0 breaks PlayerLook touch-drag");
        Assert.LessOrEqual(fx.hitStopMaxLength, 0.2f);
        Assert.Greater(fx.targetFrameRate, 29);
    }

    [Test]
    public void EnemyPrefabs_UseHitFlashShaderGraph()
    {
        GameConfig config = GameConfig.Instance;
        foreach (GameObject prefab in new[] { config.patrollerPrefab, config.shooterPrefab, config.rusherPrefab })
        {
            bool found = false;
            foreach (Renderer r in prefab.GetComponentsInChildren<Renderer>(true))
                foreach (Material m in r.sharedMaterials)
                    if (m != null && m.HasProperty("_FlashAmount")) found = true;
            Assert.IsTrue(found, prefab.name + " has no HitFlashLit material");
        }
    }
}
