using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

// The game's language: kk / ru / en. Remembered in PlayerPrefs and applied on every launch.
public static class GameLanguage
{
    public const string PREF_KEY = "lang";
    public const string DEFAULT_CODE = "kk";
    public static readonly string[] CODES = { "kk", "ru", "en" };

    public static string Current => PlayerPrefs.GetString(PREF_KEY, DEFAULT_CODE);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!LocalizationSettings.HasSettings) { Debug.LogWarning("[Loc] No Localization Settings. Run Tools → Assignment 14-15 → Build Release Pass."); return; }
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        LocalizationSettings.InitializationOperation.Completed += _ => Select(Current);
    }

    public static bool IsSupported(string code) => System.Array.IndexOf(CODES, code) >= 0;

    public static void Select(string code)
    {
        if (!IsSupported(code)) { Debug.LogWarning("[Loc] Unsupported language: " + code); code = DEFAULT_CODE; }
        if (!LocalizationSettings.HasSettings) return;
        Locale locale = LocalizationSettings.AvailableLocales.GetLocale(code);
        if (locale == null) { Debug.LogWarning("[Loc] Locale missing in Localization Settings: " + code); return; }
        PlayerPrefs.SetString(PREF_KEY, code);
        PlayerPrefs.Save();
        LocalizationSettings.SelectedLocale = locale;
    }

    static void OnLocaleChanged(Locale locale) => Loc.RaiseChanged();
}
