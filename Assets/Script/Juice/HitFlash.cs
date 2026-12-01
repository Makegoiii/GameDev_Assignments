using System.Collections.Generic;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");
    const float FALLBACK_FLASH_TIME = 0.12f;

    Renderer[] renderers;
    MaterialPropertyBlock block;
    float amount;
    int flashFrame;

    void Awake()
    {
        List<Renderer> list = new List<Renderer>();
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
            if (!(r is LineRenderer) && !(r is ParticleSystemRenderer)) list.Add(r);
        renderers = list.ToArray();
        block = new MaterialPropertyBlock();
        enabled = false;
    }

    public void Flash()
    {
        if (!Fx.IsOn) return;
        amount = 1f;
        flashFrame = Time.frameCount;
        Apply();
        enabled = true;
    }

    void Update()
    {
        if (Time.frameCount == flashFrame) return;
        FxSettings s = Fx.Settings;
        float time = s != null ? s.flashTime : FALLBACK_FLASH_TIME;
        amount = Mathf.MoveTowards(amount, 0f, Time.unscaledDeltaTime / time);
        Apply();
        if (amount <= 0f) enabled = false;
    }

    void Apply()
    {
        foreach (Renderer r in renderers)
        {
            if (r == null) continue;
            r.GetPropertyBlock(block);
            block.SetFloat(FlashAmountId, amount);
            r.SetPropertyBlock(block);
        }
    }
}
