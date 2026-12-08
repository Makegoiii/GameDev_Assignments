using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.TextCore.LowLevel;

// Localization package setup (A14-15, section 7): locales kk / ru / en, the "UI" String Table,
// and a TMP font asset that really contains the nine Kazakh letters.
public static class ReleaseLocalizationBuilder
{
    const string LOC_DIR = "Assets/Localization";
    const string SETTINGS_PATH = LOC_DIR + "/Localization Settings.asset";
    const string FONT_DIR = "Assets/Fonts";
    const string SOURCE_FONT = "Assets/TextMesh Pro/Fonts/LiberationSans.ttf";   // has Ә Ғ Қ Ң Ө Ұ Ү Һ І (checked)
    const string FONT_ASSET = FONT_DIR + "/LiberationSans kk-ru-en SDF.asset";
    const int FONT_SAMPLE_SIZE = 90;
    const int FONT_PADDING = 9;
    const int ATLAS_SIZE = 2048;

    const string LATIN = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~…—«»№";
    static readonly string[] LOCALE_NAMES = { "Kazakh", "Russian", "English" };   // same order as GameLanguage.CODES

    const string RUSSIAN = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя";

    public static StringTableCollection Build()
    {
        Directory.CreateDirectory(LOC_DIR);
        LocalizationSettings settings = EnsureSettings();
        List<Locale> locales = EnsureLocales();
        SetStartLocale(settings, GameLanguage.DEFAULT_CODE);
        StringTableCollection collection = EnsureTable(locales);
        BuildKazakhFont();
        AssetDatabase.SaveAssets();
        Debug.Log($"[A14-15] Localization: {locales.Count} locales, {ReleaseStrings.ALL.Length} keys in table '{Loc.TABLE}'.");
        return collection;
    }

    static LocalizationSettings EnsureSettings()
    {
        LocalizationSettings settings = LocalizationEditorSettings.ActiveLocalizationSettings;
        if (settings != null) return settings;
        settings = AssetDatabase.LoadAssetAtPath<LocalizationSettings>(SETTINGS_PATH);
        if (settings == null)
        {
            settings = ScriptableObject.CreateInstance<LocalizationSettings>();
            settings.name = "Localization Settings";
            AssetDatabase.CreateAsset(settings, SETTINGS_PATH);
        }
        LocalizationEditorSettings.ActiveLocalizationSettings = settings;
        return settings;
    }

    static List<Locale> EnsureLocales()
    {
        var result = new List<Locale>();
        for (int i = 0; i < GameLanguage.CODES.Length; i++)
        {
            string code = GameLanguage.CODES[i];
            var id = new LocaleIdentifier(code);
            Locale locale = LocalizationEditorSettings.GetLocale(id);
            if (locale == null)
            {
                locale = Locale.CreateLocale(id);
                locale.name = $"{LOCALE_NAMES[i]} ({code})";
                AssetDatabase.CreateAsset(locale, $"{LOC_DIR}/{locale.name}.asset");
                LocalizationEditorSettings.AddLocale(locale);
            }
            result.Add(locale);
        }
        return result;
    }

    static void SetStartLocale(LocalizationSettings settings, string code)
    {
        foreach (IStartupLocaleSelector selector in settings.GetStartupLocaleSelectors())
            if (selector is SpecificLocaleSelector specific) specific.LocaleId = new LocaleIdentifier(code);
        EditorUtility.SetDirty(settings);
    }

    static StringTableCollection EnsureTable(List<Locale> locales)
    {
        StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(Loc.TABLE)
            ?? LocalizationEditorSettings.CreateStringTableCollection(Loc.TABLE, LOC_DIR);

        foreach (Locale locale in locales)
        {
            StringTable table = collection.GetTable(locale.Identifier) as StringTable
                ?? collection.AddNewTable(locale.Identifier) as StringTable;
            string code = locale.Identifier.Code;
            foreach (ReleaseStrings.Entry e in ReleaseStrings.ALL)
            {
                if (collection.SharedData.GetEntry(e.Key) == null) collection.SharedData.AddKey(e.Key);
                table.AddEntry(e.Key, e.For(code));
            }
            EditorUtility.SetDirty(table);
        }
        EditorUtility.SetDirty(collection.SharedData);
        EditorUtility.SetDirty(collection);
        return collection;
    }

    // Font Asset Creator in code: Latin + Russian + Kazakh, then first fallback of the default TMP font.
    static void BuildKazakhFont()
    {
        Font source = AssetDatabase.LoadAssetAtPath<Font>(SOURCE_FONT);
        if (source == null) { Debug.LogError("[A14-15] Font not found: " + SOURCE_FONT); return; }

        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FONT_ASSET);
        if (font == null) font = CreateFontAsset(source);

        string chars = LATIN + RUSSIAN + ReleaseStrings.KAZAKH_LETTERS;
        if (!font.TryAddCharacters(chars, out string missing) && !string.IsNullOrEmpty(missing))
            Debug.LogError("[A14-15] The font has no glyph for: " + missing);
        EditorUtility.SetDirty(font);

        TMP_FontAsset main = TMP_Settings.defaultFontAsset;
        if (main == null) { Debug.LogWarning("[A14-15] No default TMP font in TMP Settings."); return; }
        main.fallbackFontAssetTable ??= new List<TMP_FontAsset>();
        main.fallbackFontAssetTable.Remove(font);
        main.fallbackFontAssetTable.Insert(0, font);
        EditorUtility.SetDirty(main);
    }

    static TMP_FontAsset CreateFontAsset(Font source)
    {
        Directory.CreateDirectory(FONT_DIR);
        TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(source, FONT_SAMPLE_SIZE, FONT_PADDING,
            GlyphRenderMode.SDFAA, ATLAS_SIZE, ATLAS_SIZE, AtlasPopulationMode.Dynamic, true);
        font.name = Path.GetFileNameWithoutExtension(FONT_ASSET);
        AssetDatabase.CreateAsset(font, FONT_ASSET);
        font.atlasTextures[0].name = font.name + " Atlas";
        AssetDatabase.AddObjectToAsset(font.atlasTextures[0], font);
        font.material.name = font.name + " Material";
        AssetDatabase.AddObjectToAsset(font.material, font);
        return font;
    }

    // Used by the release check: does the default font (with fallbacks) draw every Kazakh letter?
    public static bool DefaultFontHasKazakh(out string missing)
    {
        missing = ReleaseStrings.KAZAKH_LETTERS;
        TMP_FontAsset main = TMP_Settings.defaultFontAsset;
        if (main == null) return false;
        bool ok = main.HasCharacters(ReleaseStrings.KAZAKH_LETTERS, out uint[] missingCodes, true, false);
        missing = missingCodes == null ? "" : string.Concat(System.Array.ConvertAll(missingCodes, c => char.ConvertFromUtf32((int)c)));
        return ok;
    }
}
