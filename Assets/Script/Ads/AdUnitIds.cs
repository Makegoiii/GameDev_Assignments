// Ad unit IDs. During development ONLY Google's test units (they start with TEST_PUBLISHER).
// Real IDs go here only for the final store build, never for a build you test with.
public static class AdUnitIds
{
    public const string TEST_PUBLISHER = "ca-app-pub-3940256099942544";

#if UNITY_IOS
    public const string Banner = "ca-app-pub-3940256099942544/2934735716";
    public const string Interstitial = "ca-app-pub-3940256099942544/4411468910";
    public const string Rewarded = "ca-app-pub-3940256099942544/1712485313";
#else
    public const string Banner = "ca-app-pub-3940256099942544/6300978111";
    public const string Interstitial = "ca-app-pub-3940256099942544/1033173712";
    public const string Rewarded = "ca-app-pub-3940256099942544/5224354917";
#endif

    public static bool IsTestId(string id) => id != null && id.StartsWith(TEST_PUBLISHER + "/");

    public static bool AllAreTestIds => IsTestId(Banner) && IsTestId(Interstitial) && IsTestId(Rewarded);
}
