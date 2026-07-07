using UnityEngine;
using UnityEngine.UI;

public static class ScreenFXUtils
{
    public static void MoveImage(RectTransform image, Vector2 targetAnchoredPos)
    {
        LeanTween.value(
            image.gameObject,
            image.anchoredPosition,
            targetAnchoredPos,
            0.1f)
            .setOnUpdate((Vector2 pos) =>
            {
                image.anchoredPosition = pos;
            })
            .setEaseOutBack();
    }

    //--------------------------------------------------------
    // SCREEN RIPPLE
    //--------------------------------------------------------

    public static void ScreenRipple(
        RectTransform ripple,
        Vector2 screenPosition,
        float maxScale = 6f,
        float duration = .45f)
    {
        LeanTween.cancel(ripple);

        ripple.gameObject.SetActive(true);

        ripple.position = screenPosition;
        ripple.localScale = Vector3.zero;

        Image image = ripple.GetComponent<Image>();

        if (image != null)
        {
            Color c = image.color;
            c.a = 1;
            image.color = c;

            LeanTween.value(ripple.gameObject, 1, 0, duration)
                .setOnUpdate(a =>
                {
                    c.a = a;
                    image.color = c;
                });
        }

        LeanTween.scale(
            ripple,
            Vector3.one * maxScale,
            duration)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                ripple.gameObject.SetActive(false);
            });
    }

    //--------------------------------------------------------
    // TOUCH SPRITE
    //--------------------------------------------------------

    public static void TouchSprite(
        RectTransform sprite,
        Vector2 screenPosition,
        float duration = .35f)
    {
        LeanTween.cancel(sprite);

        sprite.gameObject.SetActive(true);

        sprite.position = screenPosition;
        sprite.localScale = Vector3.zero;

        LeanTween.scale(
            sprite,
            Vector3.one,
            duration * .4f)
            .setEaseOutBack();

        LeanTween.scale(
            sprite,
            Vector3.zero,
            duration)
            .setDelay(duration * .6f)
            .setEaseInBack()
            .setOnComplete(() =>
            {
                sprite.gameObject.SetActive(false);
            });
    }

    //--------------------------------------------------------
    // TOUCH GLOW
    //--------------------------------------------------------

    public static void TouchGlow(
        Image glow,
        Vector2 screenPosition,
        Color color,
        float duration = .3f)
    {
        LeanTween.cancel(glow.gameObject);

        glow.gameObject.SetActive(true);

        glow.rectTransform.position = screenPosition;

        glow.color = color;

        glow.rectTransform.localScale = Vector3.one;

        LeanTween.scale(
            glow.rectTransform,
            Vector3.one * 2f,
            duration);

        LeanTween.value(
            glow.gameObject,
            1,
            0,
            duration)
            .setOnUpdate(a =>
            {
                Color c = glow.color;
                c.a = a;
                glow.color = c;
            })
            .setOnComplete(() =>
            {
                glow.gameObject.SetActive(false);
            });
    }

    //--------------------------------------------------------
    // TOUCH BURST
    //--------------------------------------------------------

    public static void TouchBurst(
        ParticleSystem particles,
        Vector2 screenPosition)
    {
        if (particles == null)
            return;

        particles.transform.position = screenPosition;

        particles.Stop(true,
            ParticleSystemStopBehavior.StopEmittingAndClear);

        particles.Play();
    }

    //--------------------------------------------------------
    // TOUCH RING
    //--------------------------------------------------------

    public static void TouchRing(
        RectTransform ring,
        Vector2 screenPosition)
    {
        ScreenRipple(
            ring,
            screenPosition,
            3,
            .3f);
    }

    //--------------------------------------------------------
    // TOUCH SCALE
    //--------------------------------------------------------

    public static void TouchScale(
        RectTransform sprite)
    {
        LeanTween.cancel(sprite);

        sprite.localScale = Vector3.zero;

        LeanTween.scale(
            sprite,
            Vector3.one * 1.25f,
            .15f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(
                    sprite,
                    Vector3.one,
                    .12f)
                    .setEaseOutBack();
            });
    }

    //--------------------------------------------------------
    // CLICK INDICATOR
    //--------------------------------------------------------

    public static void ClickIndicator(
        RectTransform sprite,
        Vector2 screenPosition)
    {
        sprite.position = screenPosition;

        TouchScale(sprite);

        LeanTween.value(
            sprite.gameObject,
            1,
            0,
            .4f)
            .setOnUpdate(a =>
            {
                Image img = sprite.GetComponent<Image>();

                if (img != null)
                {
                    Color c = img.color;
                    c.a = a;
                    img.color = c;
                }
            })
            .setOnComplete(() =>
            {
                sprite.gameObject.SetActive(false);
            });
    }

    //--------------------------------------------------------
    // PARTICLE EXPLOSION
    //--------------------------------------------------------

    public static void TouchExplosion(
        ParticleSystem particles,
        Vector2 screenPosition)
    {
        particles.transform.position = screenPosition;

        particles.Emit(30);
    }

    //--------------------------------------------------------
    // STOP
    //--------------------------------------------------------

    public static void Stop(GameObject obj)
    {
        LeanTween.cancel(obj);
    }
}