using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// Assignment 14-15: ad rules, pool reuse, kk / ru / en texts.
public class ReleaseTests
{
    readonly List<GameObject> created = new List<GameObject>();

    [TearDown]
    public void TearDown()
    {
        foreach (GameObject go in created) if (go != null) Object.DestroyImmediate(go);
        created.Clear();
        GameObject holder = GameObject.Find("[Pools]");
        if (holder != null) Object.DestroyImmediate(holder);
    }

    // ---------- Ads ----------

    [Test]
    public void DevelopmentBuildUsesOnlyGoogleTestAdUnits()
    {
        Assert.IsTrue(AdUnitIds.AllAreTestIds, "Every ad unit ID must start with " + AdUnitIds.TEST_PUBLISHER);
    }

    [Test]
    public void InterstitialCooldownBlocksSecondAdWithinThreeMinutes()
    {
        var cooldown = new AdCooldown(AdCooldown.INTERSTITIAL_GAP_SECONDS);
        Assert.IsTrue(cooldown.IsReady(10f), "first ad of the session may show");

        cooldown.MarkShown(10f);

        Assert.IsFalse(cooldown.IsReady(10f + 179f));
        Assert.IsTrue(cooldown.IsReady(10f + 180f));
    }

    [Test]
    public void IsTestIdRejectsRealPublisherIds()
    {
        Assert.IsFalse(AdUnitIds.IsTestId("ca-app-pub-1234567890123456/1111111111"));
        Assert.IsFalse(AdUnitIds.IsTestId(null));
        Assert.IsTrue(AdUnitIds.IsTestId("ca-app-pub-3940256099942544/5224354917"));
    }

    // ---------- Pool ----------

    [Test]
    public void PoolReusesTheSameObjectAfterDespawn()
    {
        GameObject prefab = MakePrefab();

        GameObject first = PrefabPool.Spawn(prefab, Vector3.zero, Quaternion.identity);
        PrefabPool.Despawn(first);
        GameObject second = PrefabPool.Spawn(prefab, Vector3.one, Quaternion.identity);

        Assert.AreSame(first, second);
        Assert.AreEqual(1, PrefabPool.CountAll(prefab));
        Assert.AreEqual(Vector3.one, second.transform.position);
        Assert.IsTrue(second.activeSelf);
    }

    [Test]
    public void DespawningTwiceDoesNotThrowOrDuplicate()
    {
        GameObject prefab = MakePrefab();
        GameObject obj = PrefabPool.Spawn(prefab, Vector3.zero, Quaternion.identity);

        PrefabPool.Despawn(obj);
        Assert.DoesNotThrow(() => PrefabPool.Despawn(obj));

        Assert.AreEqual(0, PrefabPool.CountActive(prefab));
        Assert.IsFalse(obj.activeSelf);
    }

    [Test]
    public void PoolCreatesNewObjectOnlyWhenAllAreInUse()
    {
        GameObject prefab = MakePrefab();

        GameObject a = PrefabPool.Spawn(prefab, Vector3.zero, Quaternion.identity);
        GameObject b = PrefabPool.Spawn(prefab, Vector3.zero, Quaternion.identity);

        Assert.AreNotSame(a, b);
        Assert.AreEqual(2, PrefabPool.CountAll(prefab));
    }

    GameObject MakePrefab()
    {
        GameObject prefab = new GameObject("TestPrefab");
        created.Add(prefab);
        return prefab;
    }

    // ---------- Localization ----------

    [Test]
    public void EveryKeyIsUniqueAndHasAllThreeLanguages()
    {
        var keys = new HashSet<string>();
        foreach (ReleaseStrings.Entry e in ReleaseStrings.ALL)
        {
            Assert.IsTrue(keys.Add(e.Key), "duplicate key " + e.Key);
            Assert.IsFalse(string.IsNullOrWhiteSpace(e.En), e.Key + " en");
            Assert.IsFalse(string.IsNullOrWhiteSpace(e.Ru), e.Key + " ru");
            Assert.IsFalse(string.IsNullOrWhiteSpace(e.Kk), e.Key + " kk");
        }
    }

    [Test]
    public void TranslationsKeepTheSamePlaceholders()
    {
        foreach (ReleaseStrings.Entry e in ReleaseStrings.ALL)
        {
            string en = Placeholders(e.En);
            Assert.AreEqual(en, Placeholders(e.Ru), e.Key + " ru");
            Assert.AreEqual(en, Placeholders(e.Kk), e.Key + " kk");
        }
    }

    [Test]
    public void EverySceneTextPointsToAnExistingKey()
    {
        var keys = new HashSet<string>(ReleaseStrings.ALL.Select(e => e.Key));
        foreach (var pair in ReleaseStrings.SCENE_TEXT_KEYS)
            Assert.IsTrue(keys.Contains(pair.Value), pair.Key + " → " + pair.Value);
    }

    [Test]
    public void SceneTextMatchIgnoresLineBreaksAndIndentation()
    {
        string fromScene = "Reset all progress?\n\n    <size=70%>Unlocked levels and best scores will be deleted. Settings stay.</size>";

        Assert.IsTrue(ReleaseStrings.TryGetSceneKey(fromScene, out string key));
        Assert.AreEqual("msg_reset_confirm", key);
    }

    [Test]
    public void LanguageCodesAreKazakhRussianEnglish()
    {
        CollectionAssert.AreEqual(new[] { "kk", "ru", "en" }, GameLanguage.CODES);
        Assert.IsTrue(GameLanguage.IsSupported(GameLanguage.DEFAULT_CODE));
        Assert.IsFalse(GameLanguage.IsSupported("de"));
    }

    static string Placeholders(string text) =>
        string.Join(",", Regex.Matches(text, @"\{\d+\}").Cast<Match>().Select(m => m.Value).OrderBy(v => v));
}
