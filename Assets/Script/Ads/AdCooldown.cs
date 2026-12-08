// "At most one full-screen ad per N seconds": counts from the last full-screen ad of ANY kind,
// so a rewarded ad the player chose also delays the next interstitial.
public sealed class AdCooldown
{
    public const float INTERSTITIAL_GAP_SECONDS = 180f;

    readonly float gapSeconds;
    float lastShownAt = float.NegativeInfinity;

    public AdCooldown(float gapSeconds) => this.gapSeconds = gapSeconds;

    public bool IsReady(float now) => now - lastShownAt >= gapSeconds;

    public void MarkShown(float now) => lastShownAt = now;
}
