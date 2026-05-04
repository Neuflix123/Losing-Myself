using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SanityEffects : MonoBehaviour
{
    [Header("Reference")]
    public PlayerStatus player;          // drag Player ke sini
    public Volume globalVolume;          // drag Global Volume ke sini

    private Vignette vignette;
    private Bloom bloom;

    void Start()
    {
        // ambil efek dari Global Volume
        if (globalVolume.profile.TryGet(out vignette))
        {
            vignette.intensity.overrideState = true;
        }

        if (globalVolume.profile.TryGet(out bloom))
        {
            bloom.intensity.overrideState = true;
        }
    }

    void Update()
    {
        // persen sanity (0 - 1)
        float sanityPercent = player.currentSanity / player.maxSanity;

        // =====================
        // VIGNETTE (gelap pinggir)
        // =====================
        if (vignette != null)
        {
            vignette.intensity.value = Mathf.Lerp(0.2f, 0.5f, 1f - sanityPercent);
            vignette.smoothness.value = 0.7f;
        }

        // =====================
        // BLOOM (efek cahaya senter)
        // =====================
        if (bloom != null)
        {
            bloom.intensity.value = Mathf.Lerp(0.3f, 1.2f, 1f - sanityPercent);
        }
    }
}