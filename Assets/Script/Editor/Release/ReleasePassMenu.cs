using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools → Assignment 14-15: one button for the whole release pass, the version code bump,
// and a check that lists every A14-15 rule the project still breaks.
public static class ReleasePassMenu
{
    const string GITIGNORE = ".gitignore";
    static readonly string[] IGNORED_SECRETS = { "*.keystore", "*.jks" };

    [MenuItem("Tools/Assignment 14-15/Build Release Pass")]
    public static void BuildFromMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Build();
    }

    public static void Build()
    {
        ReleasePlayerSettings.Apply();
        var table = ReleaseLocalizationBuilder.Build();
        ReleaseSceneBuilder.Build(table);
        AssetDatabase.SaveAssets();
        Check();
    }

    [MenuItem("Tools/Assignment 14-15/Bump Version Code (+1 before every upload)")]
    public static void BumpVersionCode() => ReleasePlayerSettings.BumpVersionCode();

    [MenuItem("Tools/Assignment 14-15/Check Release")]
    public static bool Check()
    {
        List<string> problems = FindProblems();
        if (problems.Count == 0)
        {
            Debug.Log("[A14-15] Release check: all good.");
            return true;
        }
        var sb = new StringBuilder("[A14-15] Release check: " + problems.Count + " problem(s)\n");
        foreach (string p in problems) sb.AppendLine(" • " + p);
        Debug.LogWarning(sb.ToString());
        return false;
    }

    public static List<string> FindProblems()
    {
        var problems = new List<string>();
        if (!AdUnitIds.AllAreTestIds) problems.Add("Ad unit IDs are not Google's test IDs (ok ONLY for the final store build).");

        string package = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
        if (package != ReleasePlayerSettings.PACKAGE) problems.Add("Package name is " + package + ", expected " + ReleasePlayerSettings.PACKAGE);
        if ((int)PlayerSettings.Android.minSdkVersion < ReleasePlayerSettings.MIN_API) problems.Add("Minimum API level is below 24.");
        if ((int)PlayerSettings.Android.targetSdkVersion < ReleasePlayerSettings.TARGET_API) problems.Add("Target API level is below 36.");
        if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP) problems.Add("Scripting backend is not IL2CPP.");
        if ((PlayerSettings.Android.targetArchitectures & AndroidArchitecture.ARM64) == 0) problems.Add("ARM64 is not ticked.");

        CheckKeystore(problems);
        CheckGitignore(problems);

        if (!ReleaseLocalizationBuilder.DefaultFontHasKazakh(out string missing))
            problems.Add("The default TMP font (with fallbacks) has no glyph for: " + missing);
        return problems;
    }

    static void CheckKeystore(List<string> problems)
    {
        if (!PlayerSettings.Android.useCustomKeystore)
        {
            problems.Add("No custom keystore yet: Player → Publishing Settings → Keystore Manager (store it OUTSIDE the project).");
            return;
        }
        string keystore = Path.GetFullPath(PlayerSettings.Android.keystoreName ?? "");
        string project = Path.GetFullPath(Directory.GetCurrentDirectory());
        if (keystore.StartsWith(project)) problems.Add("The keystore is inside the project folder: move it out, Git must never see it.");
    }

    static void CheckGitignore(List<string> problems)
    {
        string text = File.Exists(GITIGNORE) ? File.ReadAllText(GITIGNORE) : "";
        foreach (string pattern in IGNORED_SECRETS)
            if (!text.Contains(pattern)) problems.Add(".gitignore does not ignore " + pattern);
    }
}
