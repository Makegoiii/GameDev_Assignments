using UnityEngine;

// Old level goal: survive survivalGoal seconds and the gate opens.
public class SurvivalTimer : MonoBehaviour
{
    public Animator gateAnimator;

    float t;
    bool won;

    void Update()
    {
        if (won) return;
        t += Time.deltaTime;
        if (t < GameConfig.Instance.survivalGoal) return;

        won = true;
        if (gateAnimator != null) gateAnimator.SetBool("Open", true);
    }
}
