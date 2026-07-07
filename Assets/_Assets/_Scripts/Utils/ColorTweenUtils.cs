using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class ColorTweenUtils
{
    //=========================================================
    // IMAGE
    //=========================================================

    public static void Flash(Image image, Color flashColor, float duration = 0.15f)
    {
        Color original = image.color;

        LeanTween.cancel(image.gameObject);

        LeanTween.value(image.gameObject, original, flashColor, duration)
            .setEaseOutQuad()
            .setOnUpdate(c => image.color = c)
            .setOnComplete(() =>
            {
                LeanTween.value(image.gameObject, flashColor, original, duration)
                    .setEaseInQuad()
                    .setOnUpdate(c => image.color = c);
            });
    }

    public static void FlashWhite(Image image, float duration = 0.15f)
    {
        Flash(image, Color.white, duration);
    }

    public static void FlashRed(Image image, float duration = 0.15f)
    {
        Flash(image, Color.red, duration);
    }

    public static void Tween(Image image, Color target, float duration = 0.25f)
    {
        LeanTween.cancel(image.gameObject);

        LeanTween.value(image.gameObject, image.color, target, duration)
            .setEaseInOutQuad()
            .setOnUpdate(c => image.color = c);
    }

    //=========================================================
    // TMP TEXT
    //=========================================================

    public static void Flash(TMP_Text text, Color flashColor, float duration = 0.15f)
    {
        Color original = text.color;

        LeanTween.cancel(text.gameObject);

        LeanTween.value(text.gameObject, original, flashColor, duration)
            .setEaseOutQuad()
            .setOnUpdate(c => text.color = c)
            .setOnComplete(() =>
            {
                LeanTween.value(text.gameObject, flashColor, original, duration)
                    .setEaseInQuad()
                    .setOnUpdate(c => text.color = c);
            });
    }

    public static void FlashWhite(TMP_Text text)
    {
        Flash(text, Color.white);
    }

    public static void FlashRed(TMP_Text text)
    {
        Flash(text, Color.red);
    }

    public static void Tween(TMP_Text text, Color target, float duration = 0.25f)
    {
        LeanTween.cancel(text.gameObject);

        LeanTween.value(text.gameObject, text.color, target, duration)
            .setEaseInOutQuad()
            .setOnUpdate(c => text.color = c);
    }

    //=========================================================
    // SPRITE RENDERER
    //=========================================================

    public static void Flash(SpriteRenderer sprite, Color flashColor, float duration = 0.15f)
    {
        Color original = sprite.color;

        LeanTween.cancel(sprite.gameObject);

        LeanTween.value(sprite.gameObject, original, flashColor, duration)
            .setEaseOutQuad()
            .setOnUpdate(c => sprite.color = c)
            .setOnComplete(() =>
            {
                LeanTween.value(sprite.gameObject, flashColor, original, duration)
                    .setEaseInQuad()
                    .setOnUpdate(c => sprite.color = c);
            });
    }

    public static void Tween(SpriteRenderer sprite, Color target, float duration = 0.25f)
    {
        LeanTween.cancel(sprite.gameObject);

        LeanTween.value(sprite.gameObject, sprite.color, target, duration)
            .setEaseInOutQuad()
            .setOnUpdate(c => sprite.color = c);
    }

    //=========================================================
    // TINT
    //=========================================================

    public static void Tint(Image image, Color tint, float duration = 0.2f)
    {
        Tween(image, tint, duration);
    }

    public static void Tint(SpriteRenderer sprite, Color tint, float duration = 0.2f)
    {
        Tween(sprite, tint, duration);
    }

    public static void Tint(TMP_Text text, Color tint, float duration = 0.2f)
    {
        Tween(text, tint, duration);
    }

    //=========================================================
    // GRADIENT LOOP
    //=========================================================

    public static LTDescr Gradient(Image image,
        Color a,
        Color b,
        float duration = 0.6f)
    {
        image.color = a;

        return LeanTween.value(image.gameObject, a, b, duration)
            .setEaseInOutSine()
            .setLoopPingPong()
            .setOnUpdate(c => image.color = c);
    }

    public static LTDescr Gradient(TMP_Text text,
        Color a,
        Color b,
        float duration = 0.6f)
    {
        text.color = a;

        return LeanTween.value(text.gameObject, a, b, duration)
            .setEaseInOutSine()
            .setLoopPingPong()
            .setOnUpdate(c => text.color = c);
    }

    //=========================================================
    // SPRITE FLASHING
    //=========================================================

    public static LTDescr Blink(SpriteRenderer sprite, float interval = 0.08f)
    {
        return LeanTween.value(sprite.gameObject, 1f, 0f, interval)
            .setLoopPingPong()
            .setRepeat(-1)
            .setOnUpdate(a =>
            {
                Color c = sprite.color;
                c.a = a;
                sprite.color = c;
            });
    }

    public static LTDescr Blink(Image image, float interval = 0.08f)
    {
        return LeanTween.value(image.gameObject, 1f, 0f, interval)
            .setLoopPingPong()
            .setRepeat(-1)
            .setOnUpdate(a =>
            {
                Color c = image.color;
                c.a = a;
                image.color = c;
            });
    }

    public static LTDescr Blink(TMP_Text text, float interval = 0.08f)
    {
        return LeanTween.value(text.gameObject, 1f, 0f, interval)
            .setLoopPingPong()
            .setRepeat(-1)
            .setOnUpdate(a =>
            {
                Color c = text.color;
                c.a = a;
                text.color = c;
            });
    }

    //=========================================================
    // STOP
    //=========================================================

    public static void Stop(Component component)
    {
        LeanTween.cancel(component.gameObject);
    }
}