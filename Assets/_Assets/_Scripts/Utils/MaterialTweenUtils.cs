using UnityEngine;

public static class MaterialTweenUtils
{
    //--------------------------------------------------------
    // RIPPLE
    //--------------------------------------------------------

    public static void Ripple(GameObject ripple,
        float maxScale = 5f,
        float duration = .5f)
    {
        LeanTween.cancel(ripple);

        ripple.SetActive(true);

        ripple.transform.localScale = Vector3.zero;

        LeanTween.scale(ripple,
                Vector3.one * maxScale,
                duration)
            .setEaseOutQuad();

        LeanTween.alpha(ripple, 0, duration)
            .setOnComplete(() =>
            {
                ripple.SetActive(false);
            });
    }

    //--------------------------------------------------------
    // SHOCKWAVE
    //--------------------------------------------------------

    public static void Shockwave(
        Transform shockwave,
        float scale = 15f,
        float duration = .4f)
    {
        LeanTween.cancel(shockwave.gameObject);

        shockwave.localScale = Vector3.zero;

        LeanTween.scale(
            shockwave.gameObject,
            Vector3.one * scale,
            duration)
            .setEaseOutExpo();
    }

    //--------------------------------------------------------
    // GLOW PULSE
    //--------------------------------------------------------

    public static LTDescr GlowPulse(
        Material material,
        Color emission,
        float intensity = 4f,
        float duration = .5f)
    {
        Color baseEmission =
            material.GetColor("_EmissionColor");

        return LeanTween.value(
                0,
                intensity,
                duration)
            .setLoopPingPong()
            .setOnUpdate((Color c) =>
            {
                material.SetColor(
                    "_EmissionColor",
                    emission * c);
            });
    }

    //--------------------------------------------------------
    // MATERIAL EMISSION PULSE
    //--------------------------------------------------------

    public static void EmissionPulse(
        Material material,
        Color emission,
        float peak = 6f,
        float duration = .2f)
    {
        LeanTween.value(
            0,
            peak,
            duration * .5f)
            .setOnUpdate((Color c) =>
            {
                material.SetColor(
                    "_EmissionColor",
                    emission * c);
            })
            .setOnComplete(() =>
            {
                LeanTween.value(
                    peak,
                    0,
                    duration * .5f)
                    .setOnUpdate((Color c) =>
                    {
                        material.SetColor(
                            "_EmissionColor",
                            emission * c);
                    });
            });
    }

    //--------------------------------------------------------
    // MATERIAL COLOR PULSE
    //--------------------------------------------------------

    public static void ColorPulse(
        Material material,
        Color target,
        float duration = 0.25f)
    {
        Color original = material.color;

        LeanTween.value(0f, 1f, duration * 0.5f)
            .setOnUpdate((float t) =>
            {
                material.color = Color.Lerp(original, target, t);
            })
            .setOnComplete(() =>
            {
                LeanTween.value(1f, 0f, duration * 0.5f)
                    .setOnUpdate((float t) =>
                    {
                        material.color = Color.Lerp(original, target, t);
                    });
            });
    }

    //--------------------------------------------------------
    // MATERIAL COLOR
    //--------------------------------------------------------

    public static void TweenColor(
    Material material,
    Color target,
    float duration = 0.5f)
    {
        Color original = material.color;

        LeanTween.value(0f, 1f, duration)
            .setOnUpdate((float t) =>
            {
                material.color = Color.Lerp(original, target, t);
            });
    }

    //--------------------------------------------------------
    // MATERIAL FLOAT
    //--------------------------------------------------------

    public static void TweenFloat(
        Material material,
        string property,
        float target,
        float duration)
    {
        float start =
            material.GetFloat(property);

        LeanTween.value(
            start,
            target,
            duration)
            .setOnUpdate(v =>
            {
                material.SetFloat(property, v);
            });
    }

    //--------------------------------------------------------
    // FRESNEL PULSE
    //--------------------------------------------------------

    public static void FresnelPulse(
        Material material,
        float peak = 6,
        float duration = .25f)
    {
        TweenFloat(
            material,
            "_FresnelPower",
            peak,
            duration);

        LeanTween.delayedCall(duration, () =>
        {
            TweenFloat(
                material,
                "_FresnelPower",
                1,
                duration);
        });
    }

    //--------------------------------------------------------
    // DISSOLVE
    //--------------------------------------------------------

    public static void Dissolve(
        Material material,
        float duration = .75f)
    {
        TweenFloat(
            material,
            "_Dissolve",
            1,
            duration);
    }

    public static void Undissolve(
        Material material,
        float duration = .75f)
    {
        TweenFloat(
            material,
            "_Dissolve",
            0,
            duration);
    }

    //--------------------------------------------------------
    // STOP
    //--------------------------------------------------------

    public static void Stop(GameObject obj)
    {
        LeanTween.cancel(obj);
    }
}