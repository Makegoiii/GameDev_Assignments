using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class FxManager : MonoBehaviour
{
    const int SOFT_DOT_SIZE = 32;
    static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");

    public static FxManager Instance { get; private set; }
    public static event Action<bool> Toggled;

    public bool IsOn { get; private set; } = true;
    public FxSettings Settings { get; private set; }
    public CameraShake Shake { get; private set; }
    public HitStop Stop { get; private set; }

    readonly Dictionary<FxEvent, (ParticleSystem system, BurstStyle style)> bursts =
        new Dictionary<FxEvent, (ParticleSystem, BurstStyle)>();
    Material particleMaterial;
    Texture2D softDot;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (Instance != null) return;
        FxSettings settings = GameConfig.Instance.fx;
        if (settings == null)
        {
            Debug.LogWarning("FxManager: GameConfig.fx is empty - run Tools > Assignment 13 > Build Juice Pass");
            return;
        }
        GameObject go = new GameObject("FxManager");
        DontDestroyOnLoad(go);
        go.AddComponent<FxManager>().Init(settings);
    }

    void Init(FxSettings settings)
    {
        Instance = this;
        Settings = settings;
        if (Application.isMobilePlatform) Application.targetFrameRate = settings.targetFrameRate;

        CreateParticleMaterial();
        foreach (BurstStyle style in settings.bursts)
            if (style != null && !bursts.ContainsKey(style.id))
                bursts[style.id] = (ParticleFactory.Create(style, particleMaterial, transform), style);

        Shake = gameObject.AddComponent<CameraShake>();
        Shake.Init(settings);
        Stop = gameObject.AddComponent<HitStop>();
        Stop.Init(settings);
        if (settings.showFpsCounter) gameObject.AddComponent<FpsCounter>().Init(settings, this);

        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyToScene();
    }

    void CreateParticleMaterial()
    {
        if (Settings.particleMaterial == null)
        {
            Debug.LogError("FxManager: FxSettings.particleMaterial is empty, particles are off");
            return;
        }
        softDot = ParticleFactory.MakeSoftDot(SOFT_DOT_SIZE);
        particleMaterial = new Material(Settings.particleMaterial) { name = "FxParticle (runtime)" };
        particleMaterial.SetTexture(BaseMapId, softDot);
    }

    public void Burst(FxEvent id, Vector3 position)
    {
        if (particleMaterial == null || !bursts.TryGetValue(id, out var b)) return;
        ParticleFactory.Emit(b.system, b.style, position);
    }

    public void Toggle() => SetOn(!IsOn);

    public void SetOn(bool on)
    {
        IsOn = on;
        if (!on)
        {
            Shake.Clear();
            Stop.Cancel();
            ClearParticles();
        }
        ApplyToScene();
        Toggled?.Invoke(on);
    }

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k != null && k.fKey.wasPressedThisFrame) Toggle();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Shake.Clear();
        Stop.Cancel();
        ClearParticles();
        ApplyToScene();
    }

    void ApplyToScene()
    {
        foreach (Volume v in FindObjectsByType<Volume>())
            v.weight = IsOn ? 1f : 0f;
        foreach (Camera cam in Camera.allCameras)
        {
            UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
            if (data != null) data.renderPostProcessing = true;
        }
    }

    void ClearParticles()
    {
        foreach (var b in bursts.Values)
            if (b.system != null) b.system.Clear();
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (Instance == this) Instance = null;
        if (particleMaterial != null) Destroy(particleMaterial);
        if (softDot != null) Destroy(softDot);
    }
}
