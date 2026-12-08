using System;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

// Texts that code builds at runtime (counters, results, death screen).
// Static scene texts use a Localize String Event component instead (added by the Release Pass builder).
// Every call passes the English text as a fallback, so a missing key never shows an empty label.
public static class Loc
{
    public const string TABLE = "UI";

    // Raised after the player picks another language. Labels built in code refresh on it.
    public static event Action Changed;

    public static string Get(string key, string fallback)
    {
        if (!LocalizationSettings.HasSettings) return fallback;
        try
        {
            StringTable table = LocalizationSettings.StringDatabase.GetTable(TABLE);
            StringTableEntry entry = table != null ? table.GetEntry(key) : null;
            string value = entry != null ? entry.GetLocalizedString() : null;
            return string.IsNullOrEmpty(value) ? fallback : value;
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Loc] " + key + ": " + e.Message);
            return fallback;
        }
    }

    public static string Format(string key, string fallback, params object[] args) =>
        string.Format(Get(key, fallback), args);

    internal static void RaiseChanged() => Changed?.Invoke();
}
