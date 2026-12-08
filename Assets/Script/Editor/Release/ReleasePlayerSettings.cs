using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Player settings for the Google Play release (A14-15, section 4). Package name is permanent on Google Play.
public static class ReleasePlayerSettings
{
    public const string COMPANY = "Makegoiii";
    public const string PRODUCT = "7 Qaraqshy";
    public const string PACKAGE = "com.makegoiii.qaraqshy";
    public const string VERSION = "1.0.0";
    public const int MIN_API = 24;      // AdMob and Firebase need Android 7.0+
    public const int TARGET_API = 36;   // Google Play rule for new apps

    const string ICON_PATH = "Assets/Art/Store/icon_512.png";   // made by Tools/store_gen/make_store_art.py
    const string ADMOB_SETTINGS_PATH = "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";
    // Google's sample app IDs: safe during development. Your own app IDs go in only for the store build.
    const string TEST_APP_ID_ANDROID = "ca-app-pub-3940256099942544~3347511713";
    const string TEST_APP_ID_IOS = "ca-app-pub-3940256099942544~1458002511";

    public static void Apply()
    {
        PlayerSettings.companyName = COMPANY;
        PlayerSettings.productName = PRODUCT;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PACKAGE);
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, PACKAGE);
        PlayerSettings.bundleVersion = VERSION;
        if (PlayerSettings.Android.bundleVersionCode < 1) PlayerSettings.Android.bundleVersionCode = 1;

        if ((int)PlayerSettings.Android.minSdkVersion < MIN_API)
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)MIN_API;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)TARGET_API;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        ApplyIcon();
        ApplyAdMobAppIds();
        AssetDatabase.SaveAssets();
        Debug.Log($"[A14-15] Player settings: {PRODUCT} · {PACKAGE} · {VERSION} ({PlayerSettings.Android.bundleVersionCode}) · " +
                  $"API {(int)PlayerSettings.Android.minSdkVersion}–{TARGET_API} · IL2CPP · ARM64");
    }

    // +1 before every upload: Google Play refuses a version code it has already seen.
    public static int BumpVersionCode()
    {
        int code = PlayerSettings.Android.bundleVersionCode + 1;
        PlayerSettings.Android.bundleVersionCode = code;
        PlayerSettings.iOS.buildNumber = code.ToString();
        AssetDatabase.SaveAssets();
        Debug.Log("[A14-15] Bundle Version Code → " + code);
        return code;
    }

    // Default icon = the 512 × 512 store icon; Unity scales it for Adaptive / Round / Legacy.
    static void ApplyIcon()
    {
        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(ICON_PATH);
        if (icon == null) { Debug.LogWarning("[A14-15] No icon at " + ICON_PATH); return; }
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
    }

    static void ApplyAdMobAppIds()
    {
        ScriptableObject settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ADMOB_SETTINGS_PATH) ?? CreateAdMobSettings();
        if (settings == null)
        {
            Debug.LogWarning("[A14-15] AdMob settings not found. Open Assets → Google Mobile Ads → Settings once, then run the builder again.");
            return;
        }
        SerializedObject so = new SerializedObject(settings);
        SetIfEmpty(so, "adMobAndroidAppId", TEST_APP_ID_ANDROID);
        SetIfEmpty(so, "adMobIOSAppId", TEST_APP_ID_IOS);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // The plugin creates its settings asset the first time its Settings window opens (internal LoadInstance).
    static ScriptableObject CreateAdMobSettings()
    {
        System.Type type = TypeCache.GetTypesDerivedFrom<ScriptableObject>()
            .FirstOrDefault(t => t.FullName == "GoogleMobileAds.Editor.GoogleMobileAdsSettings");
        MethodInfo load = type?.GetMethod("LoadInstance", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        return load?.Invoke(null, null) as ScriptableObject;
    }

    static void SetIfEmpty(SerializedObject so, string property, string value)
    {
        SerializedProperty p = so.FindProperty(property);
        if (p == null) { Debug.LogWarning("[A14-15] AdMob settings: no field " + property + ". Set the App ID by hand."); return; }
        if (string.IsNullOrEmpty(p.stringValue)) p.stringValue = value;
    }
}
