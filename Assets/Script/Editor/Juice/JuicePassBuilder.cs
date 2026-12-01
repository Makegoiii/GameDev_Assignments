using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class JuicePassBuilder
{
    const string ROOT = "Assets/Juice";
    const string MATERIALS = ROOT + "/Materials";
    const string GRAPH_PATH = ROOT + "/Shaders/HitFlashLit.shadergraph";
    const string PARTICLE_MAT = MATERIALS + "/FxParticle.mat";
    const string URP_PARTICLE_MAT = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/ParticlesUnlit.mat";
    const string PROFILE_PATH = ROOT + "/GamePostFX.asset";
    const string SETTINGS_PATH = "Assets/Data/FxSettings.asset";
    const string LEVEL_SCENE = "Assets/Scenes/DataLevel.unity";
    const string VOLUME_NAME = "PostFX Volume";

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
    static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");

    [MenuItem("Tools/Assignment 13/Build Juice Pass")]
    public static void BuildFromMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Build();
    }

    public static void Build()
    {
        AssetDatabase.ImportAsset(GRAPH_PATH, ImportAssetOptions.ForceUpdate);
        Material particle = MakeParticleMaterial();
        FxSettings settings = MakeSettings(particle);
        LinkToGameConfig(settings);
        int swapped = UseFlashShaderOnEnemies();
        VolumeProfile profile = MakeProfile();
        SetupLevelScene(profile);
        AssetDatabase.SaveAssets();
        Debug.Log("Juice Pass built: " + settings.bursts.Length + " particle events, flash shader on " + swapped + " enemy renderers");
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, slash));
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }

    static Material MakeParticleMaterial()
    {
        EnsureFolder(MATERIALS);
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(PARTICLE_MAT);
        if (mat != null) return mat;
        if (!AssetDatabase.CopyAsset(URP_PARTICLE_MAT, PARTICLE_MAT))
            throw new System.InvalidOperationException("Could not copy " + URP_PARTICLE_MAT);
        return AssetDatabase.LoadAssetAtPath<Material>(PARTICLE_MAT);
    }

    static FxSettings MakeSettings(Material particle)
    {
        FxSettings s = AssetDatabase.LoadAssetAtPath<FxSettings>(SETTINGS_PATH);
        if (s == null)
        {
            s = ScriptableObject.CreateInstance<FxSettings>();
            AssetDatabase.CreateAsset(s, SETTINGS_PATH);
        }
        if (s.bursts == null || s.bursts.Length == 0) s.bursts = JuiceDefaults.Bursts();
        s.particleMaterial = particle;
        EditorUtility.SetDirty(s);
        return s;
    }

    static void LinkToGameConfig(FxSettings settings)
    {
        GameConfig config = Resources.Load<GameConfig>("GameConfig");
        if (config == null) throw new System.InvalidOperationException("Resources/GameConfig.asset missing");
        config.fx = settings;
        EditorUtility.SetDirty(config);
    }

    static int UseFlashShaderOnEnemies()
    {
        Shader flash = AssetDatabase.LoadAssetAtPath<Shader>(GRAPH_PATH);
        if (flash == null) throw new System.InvalidOperationException("Shader Graph did not import: " + GRAPH_PATH);

        GameConfig config = Resources.Load<GameConfig>("GameConfig");
        Dictionary<Material, Material> copies = new Dictionary<Material, Material>();
        int count = 0;
        foreach (GameObject prefab in new[] { config.patrollerPrefab, config.shooterPrefab, config.rusherPrefab })
            if (prefab != null) count += SwapPrefab(prefab, flash, copies);
        return count;
    }

    static int SwapPrefab(GameObject prefab, Shader flash, Dictionary<Material, Material> copies)
    {
        string path = AssetDatabase.GetAssetPath(prefab);
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        int count = 0;
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            if (r is LineRenderer || r is ParticleSystemRenderer) continue;
            Material[] mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
                if (CanFlash(mats[i], flash)) mats[i] = FlashCopy(mats[i], flash, copies);
            r.sharedMaterials = mats;
            count++;
        }
        if (root.GetComponent<HitFlash>() == null) root.AddComponent<HitFlash>();
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        return count;
    }

    static bool CanFlash(Material m, Shader flash) =>
        m != null && m.shader != flash && !(m.HasProperty(BaseMapId) && m.GetTexture(BaseMapId) != null);

    static Material FlashCopy(Material source, Shader flash, Dictionary<Material, Material> copies)
    {
        if (copies.TryGetValue(source, out Material done)) return done;
        string path = MATERIALS + "/HitFlash_" + source.name + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(flash);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.shader = flash;
        if (source.HasProperty(BaseColorId)) mat.SetColor(BaseColorId, source.GetColor(BaseColorId));
        if (source.HasProperty(SmoothnessId)) mat.SetFloat(SmoothnessId, source.GetFloat(SmoothnessId));
        mat.enableInstancing = true;
        EditorUtility.SetDirty(mat);
        copies[source] = mat;
        return mat;
    }

    static VolumeProfile MakeProfile()
    {
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(PROFILE_PATH);
        if (profile != null) return profile;

        profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, PROFILE_PATH);

        Bloom bloom = Add<Bloom>(profile);
        bloom.threshold.Override(1f);
        bloom.intensity.Override(0.6f);
        bloom.scatter.Override(0.6f);
        bloom.highQualityFiltering.Override(false);
        bloom.downscale.Override(BloomDownscaleMode.Quarter);

        ColorAdjustments color = Add<ColorAdjustments>(profile);
        color.postExposure.Override(0.1f);
        color.contrast.Override(12f);
        color.saturation.Override(10f);

        Vignette vignette = Add<Vignette>(profile);
        vignette.intensity.Override(0.25f);
        vignette.smoothness.Override(0.45f);

        EditorUtility.SetDirty(profile);
        return profile;
    }

    static T Add<T>(VolumeProfile profile) where T : VolumeComponent
    {
        T c = profile.Add<T>(true);
        c.name = typeof(T).Name;
        c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
        AssetDatabase.AddObjectToAsset(c, profile);
        return c;
    }

    static void SetupLevelScene(VolumeProfile profile)
    {
        var scene = EditorSceneManager.OpenScene(LEVEL_SCENE, OpenSceneMode.Single);
        Volume volume = null;
        foreach (Volume v in Object.FindObjectsByType<Volume>())
            if (v.name == VOLUME_NAME) volume = v;
        if (volume == null) volume = new GameObject(VOLUME_NAME).AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 1f;
        volume.sharedProfile = profile;

        foreach (Camera cam in Object.FindObjectsByType<Camera>())
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
