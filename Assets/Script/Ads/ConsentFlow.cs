using System;
using System.Collections.Generic;
using UnityEngine;
#if GOOGLE_MOBILE_ADS
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
#endif

// Google UMP consent: runs on every launch BEFORE any ad request.
// EEA / UK / Switzerland players see the consent message from AdMob → Privacy & messaging.
public static class ConsentFlow
{
    // Development builds pretend to be in the EEA so the form shows up in Almaty too.
    // Add your phone's hashed ID here: it is printed in logcat as "Use new ConsentDebugSettings()...".
    static readonly List<string> TEST_DEVICE_HASHED_IDS = new List<string>();

    public static bool CanRequestAds
    {
        get
        {
#if GOOGLE_MOBILE_ADS
            return ConsentInformation.CanRequestAds();
#else
            return false;
#endif
        }
    }

    public static bool PrivacyOptionsRequired
    {
        get
        {
#if GOOGLE_MOBILE_ADS && !UNITY_EDITOR
            return ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
#else
            return false;
#endif
        }
    }

    // onReady runs once, only if ads may be requested (fresh consent or consent from an earlier launch).
    public static void Run(Action onReady)
    {
#if GOOGLE_MOBILE_ADS && UNITY_EDITOR
        // The Editor has only a placeholder UMP client: it never shows a form and never gives consent,
        // so ads would never start. The real consent check runs on the phone.
        Debug.Log("[Ads] Editor: consent form skipped (works only on a device). Starting placeholder ads.");
        onReady?.Invoke();
#elif GOOGLE_MOBILE_ADS
        ConsentInformation.Update(BuildRequest(), updateError =>
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (updateError != null)
                {
                    // Consent from an earlier launch may still allow ads.
                    Debug.LogWarning("[Ads] Consent update failed: " + updateError.Message);
                    StartIfAllowed(onReady);
                    return;
                }
                ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        if (formError != null) Debug.LogWarning("[Ads] Consent form: " + formError.Message);
                        StartIfAllowed(onReady);
                    }));
            }));
#else
        Debug.Log("[Ads] Google Mobile Ads plugin not installed: no consent form, no ads.");
#endif
    }

    // Settings → "Privacy options". The player can change the choice at any time.
    public static void ShowPrivacyOptions(Action onClosed)
    {
#if GOOGLE_MOBILE_ADS
        ConsentForm.ShowPrivacyOptionsForm(error =>
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (error != null) Debug.LogWarning("[Ads] Privacy options: " + error.Message);
                onClosed?.Invoke();
            }));
#else
        onClosed?.Invoke();
#endif
    }

#if GOOGLE_MOBILE_ADS
    static void StartIfAllowed(Action onReady)
    {
        if (CanRequestAds) onReady?.Invoke();
        else Debug.Log("[Ads] No consent: no ads this launch.");
    }

    static ConsentRequestParameters BuildRequest()
    {
        var request = new ConsentRequestParameters();
        if (!Debug.isDebugBuild) return request;
        request.ConsentDebugSettings = new ConsentDebugSettings
        {
            DebugGeography = DebugGeography.EEA,
            TestDeviceHashedIds = TEST_DEVICE_HASHED_IDS,
        };
        return request;
    }
#endif
}
