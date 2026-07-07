using UnityEngine;

public static class LightTweenUtils
{
    //--------------------------------------------------------
    // LIGHT FLASH
    //--------------------------------------------------------

    public static void Flash(
        Light light,
        float flashIntensity = 8f,
        float duration = .15f)
    {
        if (light == null)
            return;

        LeanTween.cancel(light.gameObject);

        float original = light.intensity;

        LeanTween.value(
            light.gameObject,
            original,
            flashIntensity,
            duration * .5f)
            .setEaseOutQuad()
            .setOnUpdate(v =>
            {
                light.intensity = v;
            })
            .setOnComplete(() =>
            {
                LeanTween.value(
                    light.gameObject,
                    flashIntensity,
                    original,
                    duration * .5f)
                    .setEaseInQuad()
                    .setOnUpdate(v =>
                    {
                        light.intensity = v;
                    });
            });
    }

    //--------------------------------------------------------
    // INTENSITY PULSE
    //--------------------------------------------------------

    public static LTDescr PulseIntensity(
        Light light,
        float amount = 2f,
        float speed = .4f)
    {
        if (light == null)
            return null;

        LeanTween.cancel(light.gameObject);

        float original = light.intensity;

        return LeanTween.value(
            light.gameObject,
            original,
            original + amount,
            speed)
            .setEaseInOutSine()
            .setLoopPingPong()
            .setOnUpdate(v =>
            {
                light.intensity = v;
            });
    }

    //--------------------------------------------------------
    // COLOR PULSE
    //--------------------------------------------------------

    public static LTDescr PulseColor(
        Light light,
        Color targetColor,
        float speed = .5f)
    {
        if (light == null)
            return null;

        LeanTween.cancel(light.gameObject);

        Color original = light.color;

        return LeanTween.value(
            light.gameObject,
            original,
            targetColor,
            speed)
            .setEaseInOutSine()
            .setLoopPingPong()
            .setOnUpdate(c =>
            {
                light.color = c;
            });
    }

    //--------------------------------------------------------
    // FLICKER
    //--------------------------------------------------------

    public static LTDescr Flicker(
        Light light,
        float minIntensity = .6f,
        float maxIntensity = 1.2f,
        float speed = .05f)
    {
        if (light == null)
            return null;

        LeanTween.cancel(light.gameObject);

        return LeanTween.value(
            light.gameObject,
            0f,
            1f,
            speed)
            .setRepeat(-1)
            .setOnComplete(() =>
            {
            })
            .setOnUpdate((float v) =>
            {
                light.intensity =
                    Random.Range(
                        minIntensity,
                        maxIntensity);
            });
    }

    //--------------------------------------------------------
    // FADE INTENSITY
    //--------------------------------------------------------

    public static void FadeIntensity(
        Light light,
        float target,
        float duration)
    {
        if (light == null)
            return;

        LeanTween.cancel(light.gameObject);

        LeanTween.value(
            light.gameObject,
            light.intensity,
            target,
            duration)
            .setEaseInOutSine()
            .setOnUpdate(v =>
            {
                light.intensity = v;
            });
    }

    //--------------------------------------------------------
    // TWEEN COLOR
    //--------------------------------------------------------

    public static void TweenColor(
        Light light,
        Color target,
        float duration)
    {
        if (light == null)
            return;

        LeanTween.cancel(light.gameObject);

        LeanTween.value(
            light.gameObject,
            light.color,
            target,
            duration)
            .setEaseInOutSine()
            .setOnUpdate(c =>
            {
                light.color = c;
            });
    }

    //--------------------------------------------------------
    // STOP
    //--------------------------------------------------------

    public static void Stop(Light light)
    {
        if (light == null)
            return;

        LeanTween.cancel(light.gameObject);
    }

    //--------------------------------------------------------
    // RESET
    //--------------------------------------------------------

    public static void Reset(
        Light light,
        float intensity = 1f,
        Color? color = null)
    {
        if (light == null)
            return;

        LeanTween.cancel(light.gameObject);

        light.intensity = intensity;

        if (color.HasValue)
            light.color = color.Value;
    }
}