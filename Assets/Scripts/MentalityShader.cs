using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MentalityShader : MonoBehaviour
{
    public Player player;
    public Volume globalVolume;

    private Vignette vignette;
    private ColorAdjustments colorAdjustments;
    private ChromaticAberration chromaticAberration;

    private int last_mentality;

    private void Awake()
    {
        last_mentality = player.GetComponent<Player>().Mentality;
    }

    private void Start()
    {
        if (globalVolume != null && globalVolume.profile != null)
        {
            globalVolume.profile.TryGet(out vignette);
            globalVolume.profile.TryGet(out colorAdjustments);
            globalVolume.profile.TryGet(out chromaticAberration);
        }
    }

    public void Shock(float chromaticAberrationIntensity)
    {
        chromaticAberration.intensity.value = chromaticAberrationIntensity;
    }

    // Update is called once per frame
    void Update()
    {
        int mentality = player.GetComponent<Player>().Mentality;
        if (vignette != null && colorAdjustments != null && chromaticAberration != null && mentality < -50)
        {
            // 정신력에 따라 효과 조정
            float vignetteIntensity = Mathf.Min(-mentality / 200f, 0.31f);
            float saturation = Mathf.Clamp01(1f - (-mentality / 200f));
            float chromaticAberrationIntensity = Mathf.Clamp01(-mentality / 200f);
            vignette.intensity.value = vignetteIntensity;
            colorAdjustments.saturation.value = saturation * -100f;
            colorAdjustments.contrast.value = vignetteIntensity * 100f;
            chromaticAberration.intensity.value = chromaticAberrationIntensity;
            last_mentality = mentality;
        }
    }
}
