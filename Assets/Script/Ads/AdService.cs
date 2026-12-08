using System;
using UnityEngine;
#if GOOGLE_MOBILE_ADS
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
#endif

// AdMob: rewarded (+1 life, the player chooses), interstitial (only at natural breaks, ≥ 3 min apart),
// banner (menus only). Starts by itself on launch, after the consent check.
// Without the Google Mobile Ads plugin everything here is a safe no-op.
public static class AdService
{
    static readonly AdCooldown fullScreenCooldown = new AdCooldown(AdCooldown.INTERSTITIAL_GAP_SECONDS);

    public static bool IsInitialized { get; private set; }

#if GOOGLE_MOBILE_ADS
    static RewardedAd rewarded;
    static InterstitialAd interstitial;
    static BannerView banner;
    static bool isLoadingRewarded;
    static bool isLoadingInterstitial;
#endif
    static bool wantsBanner;

    static float Now => Time.realtimeSinceStartup;

    // AdMob exists only on phones (and as placeholders in the Editor). A Mac / PC build must not call it.
    static bool IsAdPlatform =>
        Application.isEditor || Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        IsInitialized = false;
        wantsBanner = false;
    }

    // AdPlacements may ask for the banner before this runs: wantsBanner is kept and used after init.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!IsAdPlatform) { Debug.Log("[Ads] No AdMob on " + Application.platform + ": ads off."); return; }
        if (Debug.isDebugBuild && !AdUnitIds.AllAreTestIds)
            Debug.LogError("[Ads] Development build with REAL ad unit IDs. Use Google's test IDs until the store build.");
        ConsentFlow.Run(Initialize);
    }

    static void Initialize()
    {
#if GOOGLE_MOBILE_ADS
        MobileAds.Initialize(status => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            Debug.Log("[Ads] Mobile Ads initialized, loading ads.");
            IsInitialized = true;
            LoadMissing();
            if (wantsBanner) CreateBanner();
        }));
#endif
    }

    // Loads any ad that is not ready yet (for example after a load failed without internet).
    public static void LoadMissing()
    {
#if GOOGLE_MOBILE_ADS
        if (!IsInitialized) return;
        if (rewarded == null && !isLoadingRewarded) LoadRewarded();
        if (interstitial == null && !isLoadingInterstitial) LoadInterstitial();
#endif
    }

    // ---------- Rewarded ----------

    public static bool RewardReady
    {
        get
        {
#if GOOGLE_MOBILE_ADS
            return rewarded != null && rewarded.CanShowAd();
#else
            return false;
#endif
        }
    }

    // giveReward runs ONLY when the player watched the ad to the end. Closing early gives nothing.
    public static void ShowRewarded(Action giveReward)
    {
#if GOOGLE_MOBILE_ADS
        if (!RewardReady) return;
        fullScreenCooldown.MarkShown(Now);
        rewarded.Show(reward => MobileAdsEventExecutor.ExecuteInUpdate(() => giveReward?.Invoke()));
#endif
    }

#if GOOGLE_MOBILE_ADS
    static void LoadRewarded()
    {
        DisposeRewarded();
        isLoadingRewarded = true;
        RewardedAd.Load(AdUnitIds.Rewarded, new AdRequest(), (ad, error) =>
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                isLoadingRewarded = false;
                if (error != null || ad == null) { Debug.LogWarning("[Ads] Rewarded not loaded: " + error); return; }
                rewarded = ad;
                Debug.Log("[Ads] Rewarded ad loaded: \"+1 life\" button can appear.");
                rewarded.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(LoadRewarded);
                rewarded.OnAdFullScreenContentFailed += e => MobileAdsEventExecutor.ExecuteInUpdate(LoadRewarded);
            }));
    }

    static void DisposeRewarded()
    {
        if (rewarded == null) return;
        rewarded.Destroy();
        rewarded = null;
    }
#endif

    // ---------- Interstitial ----------

    // Call only at a natural break (after the results screen), never during a level.
    public static bool TryShowInterstitial()
    {
#if GOOGLE_MOBILE_ADS
        if (!fullScreenCooldown.IsReady(Now) || interstitial == null || !interstitial.CanShowAd()) return false;
        fullScreenCooldown.MarkShown(Now);
        interstitial.Show();
        return true;
#else
        return false;
#endif
    }

#if GOOGLE_MOBILE_ADS
    static void LoadInterstitial()
    {
        DisposeInterstitial();
        isLoadingInterstitial = true;
        InterstitialAd.Load(AdUnitIds.Interstitial, new AdRequest(), (ad, error) =>
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                isLoadingInterstitial = false;
                if (error != null || ad == null) { Debug.LogWarning("[Ads] Interstitial not loaded: " + error); return; }
                interstitial = ad;
                interstitial.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(LoadInterstitial);
                interstitial.OnAdFullScreenContentFailed += e => MobileAdsEventExecutor.ExecuteInUpdate(LoadInterstitial);
            }));
    }

    static void DisposeInterstitial()
    {
        if (interstitial == null) return;
        interstitial.Destroy();
        interstitial = null;
    }
#endif

    // ---------- Banner ----------

    // Menus and the win screen only. Never during a level (it would cover the joystick / HUD).
    public static void ShowBanner()
    {
        wantsBanner = true;
#if GOOGLE_MOBILE_ADS
        if (IsInitialized && banner == null) CreateBanner();
#endif
    }

    public static void HideBanner()
    {
        wantsBanner = false;
#if GOOGLE_MOBILE_ADS
        if (banner == null) return;
        banner.Destroy();
        banner = null;
#endif
    }

#if GOOGLE_MOBILE_ADS
    static void CreateBanner()
    {
        banner = new BannerView(AdUnitIds.Banner, AdSize.Banner, AdPosition.Top);
        banner.LoadAd(new AdRequest());
    }
#endif
}
