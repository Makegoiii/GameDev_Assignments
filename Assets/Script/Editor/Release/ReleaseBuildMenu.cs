using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Tools → Assignment 14-15 → Build …  One click per build kind (A14-15 part B). Output goes to Builds/ (git-ignored).
public static class ReleaseBuildMenu
{
    const string OUT_DIR = "Builds";
    const string FILE_NAME = "qaraqshy";

    [MenuItem("Tools/Assignment 14-15/Build QA APK (phones)")]
    public static void BuildQaApk() => _ = Build(appBundle: false, development: false, "qa");

    [MenuItem("Tools/Assignment 14-15/Build Profiler APK (Development + Autoconnect)")]
    public static void BuildProfilerApk() => _ = Build(appBundle: false, development: true, "profiler");

    [MenuItem("Tools/Assignment 14-15/Build Store AAB (bumps version code)")]
    public static void BuildStoreAab()
    {
        if (!HasKeystore()) return;
        ReleasePlayerSettings.BumpVersionCode();
        Build(appBundle: true, development: false, "store");
    }

    // ---------- Batch mode (command line), used to make the release files without opening the Editor ----------
    // Keystore: env QARAQSHY_KEYSTORE (path), QARAQSHY_KEYSTORE_PASS (store + key password), alias "qaraqshy".
    const string KEY_ALIAS = "qaraqshy";
    const string MAC_APP = OUT_DIR + "/mac/Qaraqshy.app";

    public static void BatchQaApk() => ExitWith(Build(appBundle: false, development: false, "qa"));

    public static void BatchProfilerApk() => ExitWith(Build(appBundle: false, development: true, "profiler"));

    public static void BatchStoreAab()
    {
        string path = System.Environment.GetEnvironmentVariable("QARAQSHY_KEYSTORE");
        string pass = System.Environment.GetEnvironmentVariable("QARAQSHY_KEYSTORE_PASS");
        if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(pass) || !File.Exists(path)) { Fail("Set QARAQSHY_KEYSTORE and QARAQSHY_KEYSTORE_PASS."); ExitWith(false); return; }
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = path;
        PlayerSettings.Android.keyaliasName = KEY_ALIAS;
        PlayerSettings.Android.keystorePass = pass;   // passwords are never saved in the project
        PlayerSettings.Android.keyaliasPass = pass;
        AssetDatabase.SaveAssets();
        ReleasePlayerSettings.BumpVersionCode();
        ExitWith(Build(appBundle: true, development: false, "store"));
    }

    // A development Mac build: run it with "-storeShots <folder>" (StoreShotRunner) to make the store screenshots.
    public static void BatchMacForScreenshots()
    {
        // Addressables (Localization tables) are built for the ACTIVE target, so switch to Mac first.
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX);
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes, locationPathName = MAC_APP, target = BuildTarget.StandaloneOSX, options = BuildOptions.Development,
        });
        ExitWith(report.summary.result == BuildResult.Succeeded);
    }

    static void ExitWith(bool ok)
    {
        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
    }

    static bool Build(bool appBundle, bool development, string kind)
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            Fail("Android Build Support is not installed. Unity Hub → Installs → 6000.6.0f1 → Add modules → " +
                 "Android Build Support (+ OpenJDK, Android SDK & NDK Tools).");
            return false;
        }
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0) { Fail("No scenes in Build Profiles."); return false; }

        Directory.CreateDirectory(OUT_DIR);
        int code = PlayerSettings.Android.bundleVersionCode;
        string path = $"{OUT_DIR}/{FILE_NAME}-{PlayerSettings.bundleVersion}-{code}-{kind}.{(appBundle ? "aab" : "apk")}";

        EditorUserBuildSettings.buildAppBundle = appBundle;
        BuildOptions options = development
            ? BuildOptions.Development | BuildOptions.ConnectWithProfiler
            : BuildOptions.None;
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes, locationPathName = path, target = BuildTarget.Android, options = options,
        });

        bool ok = report.summary.result == BuildResult.Succeeded;
        if (ok) Debug.Log($"[A14-15] Built {path} ({report.summary.totalSize / (1024 * 1024)} MB, version code {code}).");
        else Fail($"Build {report.summary.result}: {report.summary.totalErrors} error(s), see the Console.");
        return ok;
    }

    static bool HasKeystore()
    {
        if (!PlayerSettings.Android.useCustomKeystore || !File.Exists(PlayerSettings.Android.keystoreName))
        {
            Fail("No keystore: Player → Android → Publishing Settings → Keystore Manager → Create New (outside the project).");
            return false;
        }
        if (string.IsNullOrEmpty(PlayerSettings.Android.keystorePass) || string.IsNullOrEmpty(PlayerSettings.Android.keyaliasPass))
        {
            Fail("Unity forgets keystore passwords after a restart: type them in Publishing Settings, then build again.");
            return false;
        }
        return true;
    }

    static void Fail(string message)
    {
        Debug.LogError("[A14-15] " + message);
        if (!Application.isBatchMode) EditorUtility.DisplayDialog("Assignment 14-15", message, "OK");
    }
}
