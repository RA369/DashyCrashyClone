using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessingUtils : MonoBehaviour
{
    public static PostProcessingUtils Instance;

    [SerializeField] private Volume volume;

    private Bloom bloom;
    private ChromaticAberration chromatic;
    private Vignette vignette;
    private ColorAdjustments colorAdjustments;
    private DepthOfField depthOfField;
    private MotionBlur motionBlur;
    private LensDistortion lensDistortion;
    private FilmGrain filmGrain;

    private void Awake()
    {
        Instance = this;

        volume.profile.TryGet(out bloom);
        volume.profile.TryGet(out chromatic);
        volume.profile.TryGet(out vignette);
        volume.profile.TryGet(out colorAdjustments);
        volume.profile.TryGet(out depthOfField);
        volume.profile.TryGet(out motionBlur);
        volume.profile.TryGet(out lensDistortion);
        volume.profile.TryGet(out filmGrain);
    }

    //=========================================================
    // BLOOM
    //=========================================================

    public void BloomPulse(float amount = 2f, float duration = .2f)
    {
        float original = bloom.intensity.value;

        LeanTween.value(gameObject, original, amount, duration * .5f)
            .setOnUpdate(v => bloom.intensity.value = v)
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject, amount, original, duration * .5f)
                    .setOnUpdate(v => bloom.intensity.value = v);
            });
    }

    //=========================================================
    // CHROMATIC ABERRATION
    //=========================================================

    public void ChromaticPulse(float amount = 1f, float duration = .2f)
    {
        float original = chromatic.intensity.value;

        LeanTween.value(gameObject, original, amount, duration * .5f)
            .setOnUpdate(v => chromatic.intensity.value = v)
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject, amount, original, duration * .5f)
                    .setOnUpdate(v => chromatic.intensity.value = v);
            });
    }

    //=========================================================
    // VIGNETTE
    //=========================================================

    public void VignetteFlash(float amount = .45f, float duration = .2f)
    {
        float original = vignette.intensity.value;

        LeanTween.value(gameObject, original, amount, duration * .5f)
            .setOnUpdate(v => vignette.intensity.value = v)
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject, amount, original, duration * .5f)
                    .setOnUpdate(v => vignette.intensity.value = v);
            });
    }

    //=========================================================
    // COLOR GRADING
    //=========================================================

    public void SaturationShift(float saturation = -100f, float duration = .4f)
    {
        float original = colorAdjustments.saturation.value;

        LeanTween.value(gameObject, original, saturation, duration * .5f)
            .setOnUpdate(v => colorAdjustments.saturation.value = v)
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject, saturation, original, duration * .5f)
                    .setOnUpdate(v => colorAdjustments.saturation.value = v);
            });
    }

    public void ExposureShift(float exposure = 1f, float duration = .3f)
    {
        float original = colorAdjustments.postExposure.value;

        LeanTween.value(gameObject, original, exposure, duration * .5f)
            .setOnUpdate(v => colorAdjustments.postExposure.value = v)
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject, exposure, original, duration * .5f)
                    .setOnUpdate(v => colorAdjustments.postExposure.value = v);
            });
    }

    //=========================================================
    // MOTION BLUR
    //=========================================================

    public void MotionBlurPulse(float amount = .6f, float duration = .2f)
    {
        float original = motionBlur.intensity.value;

        LeanTween.value(gameObject, original, amount, duration * .5f)
            .setOnUpdate(v => motionBlur.intensity.value = v)
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject, amount, original, duration * .5f)
                    .setOnUpdate(v => motionBlur.intensity.value = v);
            });
    }

    //=========================================================
    // DEPTH OF FIELD
    //=========================================================

    public void DoFPulse(float focusDistance = .2f, float duration = .25f)
    {
        float original = depthOfField.gaussianStart.value;

        LeanTween.value(gameObject, original, focusDistance, duration * .5f)
            .setOnUpdate(v => depthOfField.gaussianStart.value = v)
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject, focusDistance, original, duration * .5f)
                    .setOnUpdate(v => depthOfField.gaussianStart.value = v);
            });
    }

    //=========================================================
    // RESET
    //=========================================================

    public void ResetEffects()
    {
        bloom.intensity.value = 0;
        chromatic.intensity.value = 0;
        vignette.intensity.value = 0;
        motionBlur.intensity.value = 0;
    }


    public void LensDistortionPunch(
    float amount = -0.45f,
    float duration = 0.18f)
    {
        if (lensDistortion == null)
            return;

        float original = lensDistortion.intensity.value;

        LeanTween.value(gameObject,
            original,
            amount,
            duration * .5f)
            .setOnUpdate(v =>
            {
                lensDistortion.intensity.value = v;
            })
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject,
                    amount,
                    original,
                    duration * .5f)
                    .setOnUpdate(v =>
                    {
                        lensDistortion.intensity.value = v;
                    });
            });
    }

    public void WhiteFlash(
    float exposure = 3f,
    float duration = .12f)
    {
        if (colorAdjustments == null)
            return;

        float original = colorAdjustments.postExposure.value;

        LeanTween.value(gameObject,
            original,
            exposure,
            duration * .5f)
            .setOnUpdate(v =>
            {
                colorAdjustments.postExposure.value = v;
            })
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject,
                    exposure,
                    original,
                    duration * .5f)
                    .setOnUpdate(v =>
                    {
                        colorAdjustments.postExposure.value = v;
                    });
            });
    }

    public void FilmGrainPulse(
    float amount = .8f,
    float duration = .25f)
    {
        if (filmGrain == null)
            return;

        float original = filmGrain.intensity.value;

        LeanTween.value(gameObject,
            original,
            amount,
            duration * .5f)
            .setOnUpdate(v =>
            {
                filmGrain.intensity.value = v;
            })
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject,
                    amount,
                    original,
                    duration * .5f)
                    .setOnUpdate(v =>
                    {
                        filmGrain.intensity.value = v;
                    });
            });
    }
}