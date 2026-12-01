public class HitStopTimer
{
    readonly float cooldown;
    readonly float maxLength;
    float startedAt = float.NegativeInfinity;
    float endsAt = float.NegativeInfinity;

    public HitStopTimer(float cooldown, float maxLength)
    {
        this.cooldown = cooldown;
        this.maxLength = maxLength;
    }

    public bool IsFrozen(float now) => now < endsAt;

    public bool Request(float now, float duration)
    {
        if (duration <= 0f) return false;
        if (IsFrozen(now))
        {
            float extended = System.Math.Min(now + duration, startedAt + maxLength);
            if (extended <= endsAt) return false;
            endsAt = extended;
            return true;
        }
        if (now - endsAt < cooldown) return false;
        startedAt = now;
        endsAt = now + System.Math.Min(duration, maxLength);
        return true;
    }

    public void Cancel() => endsAt = float.NegativeInfinity;
}
