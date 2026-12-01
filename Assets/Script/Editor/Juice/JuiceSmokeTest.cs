using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class JuiceSmokeTest
{
    const string SCENE = "Assets/Scenes/DataLevel.unity";
    const float HIT_AT = 1.5f;
    const float CHECK_AT = 2.0f;
    const float TOGGLE_AT = 2.5f;
    const float KILL_AT = 3.0f;
    const float END_AT = 4.0f;

    static readonly List<string> failures = new List<string>();
    static float startTime;
    static int stage;
    static bool exitWhenDone;

    [MenuItem("Tools/Assignment 13/Smoke Test")]
    public static void Run() => Begin(false);

    public static void RunBatch() => Begin(true);

    static void Begin(bool exit)
    {
        exitWhenDone = exit;
        failures.Clear();
        stage = 0;
        EditorSceneManager.OpenScene(SCENE);
        EditorApplication.playModeStateChanged += OnPlayMode;
        EditorApplication.EnterPlaymode();
    }

    static void OnPlayMode(PlayModeStateChange change)
    {
        if (change != PlayModeStateChange.EnteredPlayMode) return;
        startTime = Time.realtimeSinceStartup;
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        float t = Time.realtimeSinceStartup - startTime;
        if (stage == 0 && t >= HIT_AT) { stage++; HitOneEnemy(); }
        else if (stage == 1 && t >= CHECK_AT) { stage++; CheckAfterHit(); }
        else if (stage == 2 && t >= TOGGLE_AT) { stage++; CheckToggle(); }
        else if (stage == 3 && t >= KILL_AT) { stage++; KillAll(); }
        else if (stage == 4 && t >= END_AT) { stage++; Finish(); }
    }

    static void Expect(bool ok, string what)
    {
        Debug.Log("[JuiceSmoke] " + (ok ? "ok   " : "FAIL ") + what);
        if (!ok) failures.Add(what);
    }

    static void HitOneEnemy()
    {
        Expect(FxManager.Instance != null, "FxManager created");
        Expect(Volume(true), "post-processing volume on");
        EnemyHealth enemy = Object.FindAnyObjectByType<EnemyHealth>();
        Expect(enemy != null, "enemy in level");
        if (enemy == null) return;
        Expect(enemy.GetComponent<HitFlash>() != null, "enemy has HitFlash");
        enemy.TakeDamage(1, enemy.transform.position + Vector3.up);
        Expect(Time.timeScale < 1f, "hit stop slows time (" + Time.timeScale + ")");
        Expect(FlashAmount(enemy) > 0f, "shader flash _FlashAmount > 0");
        Expect(Particles("Fx_Hit") > 0, "hit sparks emitted");
    }

    static void CheckAfterHit()
    {
        Expect(Mathf.Approximately(Time.timeScale, 1f), "time scale back to 1 after hit stop");
    }

    static void CheckToggle()
    {
        FxManager.Instance.SetOn(false);
        Expect(Volume(false), "FX off: volume weight 0");
        Fx.Burst(FxEvent.Win, Vector3.up);
        Expect(Particles("Fx_Win") == 0, "FX off: no particles");
        FxManager.Instance.SetOn(true);
        Fx.Burst(FxEvent.Win, Vector3.up);
        Expect(Particles("Fx_Win") > 0, "FX on: win confetti");
    }

    static void KillAll()
    {
        foreach (EnemyHealth e in Object.FindObjectsByType<EnemyHealth>()) e.TakeDamage(1000);
    }

    static void Finish()
    {
        Expect(Mathf.Approximately(Time.timeScale, 1f), "time scale 1 after kills");
        string result = failures.Count == 0 ? "PASS" : "FAIL: " + string.Join(", ", failures);
        Debug.Log("[JuiceSmoke] " + result);
        EditorApplication.update -= Tick;
        EditorApplication.playModeStateChanged -= OnPlayMode;
        EditorApplication.ExitPlaymode();
        if (exitWhenDone) EditorApplication.Exit(failures.Count == 0 ? 0 : 1);
    }

    static bool Volume(bool on)
    {
        Volume[] all = Object.FindObjectsByType<Volume>();
        if (all.Length == 0) return false;
        foreach (Volume v in all)
            if (Mathf.Approximately(v.weight, on ? 1f : 0f) == false) return false;
        return true;
    }

    static int Particles(string name)
    {
        if (FxManager.Instance == null) return 0;
        Transform t = FxManager.Instance.transform.Find(name);
        return t != null ? t.GetComponent<ParticleSystem>().particleCount : 0;
    }

    static float FlashAmount(EnemyHealth enemy)
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        foreach (Renderer r in enemy.GetComponentsInChildren<Renderer>())
        {
            r.GetPropertyBlock(block);
            float a = block.GetFloat("_FlashAmount");
            if (a > 0f) return a;
        }
        return 0f;
    }
}
