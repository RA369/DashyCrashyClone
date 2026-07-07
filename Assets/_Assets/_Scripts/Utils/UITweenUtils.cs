using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class UITweenUtils
{
    //--------------------------------------------------------
    // BUTTON POP
    //--------------------------------------------------------

    public static void ButtonPop(RectTransform target)
    {
        LeanTween.cancel(target);

        target.localScale = Vector3.one;

        LeanTween.scale(target, Vector3.one * 1.15f, .08f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target, Vector3.one, .12f)
                    .setEaseOutBack();
            });
    }

    //--------------------------------------------------------
    // BUTTON BOUNCE
    //--------------------------------------------------------

    public static void ButtonBounce(RectTransform target)
    {
        LeanTween.cancel(target);

        float startY = target.anchoredPosition.y;

        LeanTween.moveY(target, startY + 18, .12f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.moveY(target, startY, .22f)
                    .setEaseOutBounce();
            });
    }

    //--------------------------------------------------------
    // SCORE POP
    //--------------------------------------------------------

    public static void ScorePop(TMP_Text text)
    {
        LeanTween.cancel(text.gameObject);

        text.rectTransform.localScale = Vector3.one;

        LeanTween.scale(text.rectTransform, Vector3.one * 1.35f, .1f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(text.rectTransform, Vector3.one, .18f)
                    .setEaseOutBack();
            });
    }

    //--------------------------------------------------------
    // FLOATING TEXT
    //--------------------------------------------------------

    public static void FloatingText(
        TMP_Text text,
        Vector2 move = default,
        float duration = .8f)
    {
        if (move == default)
            move = new Vector2(0, 100);

        RectTransform rt = text.rectTransform;

        Vector2 start = rt.anchoredPosition;

        LeanTween.move(rt, start + move, duration)
            .setEaseOutQuad();

        LeanTween.value(text.gameObject, 1f, 0f, duration)
            .setOnUpdate(v =>
            {
                Color c = text.color;
                c.a = v;
                text.color = c;
            });
    }

    //--------------------------------------------------------
    // DAMAGE NUMBER
    //--------------------------------------------------------

    public static void DamageNumber(TMP_Text text)
    {
        RectTransform rt = text.rectTransform;

        rt.localScale = Vector3.zero;

        LeanTween.scale(rt, Vector3.one, .18f)
            .setEaseOutBack();

        FloatingText(text, new Vector2(
            Random.Range(-40, 40),
            120), 1f);
    }

    //--------------------------------------------------------
    // UI SHAKE
    //--------------------------------------------------------

    public static void Shake(RectTransform target,
        float strength = 18,
        float duration = .2f)
    {
        LeanTween.cancel(target);

        Vector2 start = target.anchoredPosition;

        LeanTween.move(target,
            start + Random.insideUnitCircle * strength,
            .03f)
            .setLoopPingPong(Mathf.CeilToInt(duration / .06f))
            .setOnComplete(() =>
            {
                target.anchoredPosition = start;
            });
    }

    //--------------------------------------------------------
    // PROGRESS BAR
    //--------------------------------------------------------

    public static void Progress(Image image,
        float target,
        float duration = .3f)
    {
        LeanTween.value(
            image.gameObject,
            image.fillAmount,
            target,
            duration)
            .setEaseInOutQuad()
            .setOnUpdate(v =>
            {
                image.fillAmount = v;
            });
    }

    //--------------------------------------------------------
    // ICON PUNCH
    //--------------------------------------------------------

    public static void IconPunch(RectTransform target)
    {
        LeanTween.cancel(target);

        LeanTween.scale(target,
            Vector3.one * 1.3f,
            .08f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target,
                    Vector3.one,
                    .15f)
                    .setEaseOutBack();
            });
    }

    //--------------------------------------------------------
    // ICON WOBBLE
    //--------------------------------------------------------

    public static void IconWobble(RectTransform target)
    {
        LeanTween.cancel(target);

        target.localEulerAngles = Vector3.zero;

        LeanTween.rotateZ(target.gameObject, -12, .08f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.rotateZ(target.gameObject, 12, .08f)
                    .setEaseOutQuad()
                    .setOnComplete(() =>
                    {
                        LeanTween.rotateZ(target.gameObject, 0, .18f)
                            .setEaseOutElastic();
                    });
            });
    }

    //=========================================================
    // POP
    //=========================================================
    public static void Pop(RectTransform target, float scale = 1.2f, float time = 0.15f)
    {
        LeanTween.cancel(target);

        target.localScale = Vector3.one;

        LeanTween.scale(target, Vector3.one * scale, time * 0.5f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target, Vector3.one, time * 0.5f)
                    .setEaseInQuad();
            });
    }

    //=========================================================
    // PUNCH
    //=========================================================
    public static void Punch(RectTransform target, float amount = 0.3f)
    {
        LeanTween.cancel(target);

        LeanTween.scale(target, Vector3.one * (1f + amount), 0.08f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target, Vector3.one, 0.15f)
                    .setEaseOutBack();
            });
    }

    //=========================================================
    // JELLY
    //=========================================================
    public static void Jelly(RectTransform target)
    {
        LeanTween.cancel(target);

        target.localScale = Vector3.one;

        LeanTween.scale(target, new Vector3(1.25f, 0.75f, 1), 0.08f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target, new Vector3(0.85f, 1.15f, 1), 0.08f)
                    .setEaseOutQuad()
                    .setOnComplete(() =>
                    {
                        LeanTween.scale(target, Vector3.one, 0.2f)
                            .setEaseOutElastic();
                    });
            });
    }

    //=========================================================
    // BOUNCE
    //=========================================================
    public static void Bounce(RectTransform target, float height = 40f)
    {
        LeanTween.cancel(target);

        float startY = target.anchoredPosition.y;

        LeanTween.moveY(target, startY + height, 0.18f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.moveY(target, startY, 0.25f)
                    .setEaseOutBounce();
            });
    }

    //=========================================================
    // OVERSHOOT
    //=========================================================
    public static void Overshoot(RectTransform target, float scale = 1.35f)
    {
        LeanTween.cancel(target);

        LeanTween.scale(target, Vector3.one * scale, 0.18f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target, Vector3.one, 0.25f)
                    .setEaseOutBack();
            });
    }

    //=========================================================
    // ELASTIC
    //=========================================================
    public static void Elastic(RectTransform target)
    {
        LeanTween.cancel(target);

        target.localScale = Vector3.zero;

        LeanTween.scale(target, Vector3.one, 0.45f)
            .setEaseOutElastic();
    }

    //=========================================================
    // PULSE
    //=========================================================
    public static LTDescr Pulse(RectTransform target,
        float amount = 0.1f,
        float speed = 0.5f)
    {
        LeanTween.cancel(target);

        return LeanTween.scale(
                target,
                Vector3.one * (1f + amount),
                speed)
            .setEaseInOutSine()
            .setLoopPingPong();
    }

    public static void StopPulse(RectTransform target)
    {
        LeanTween.cancel(target);
        target.localScale = Vector3.one;
    }

    //=========================================================
    // WOBBLE
    //=========================================================
    public static void Wobble(RectTransform target)
    {
        LeanTween.cancel(target);

        target.localScale = Vector3.one;

        LeanTween.scale(target, new Vector3(1.15f, 0.9f, 1), 0.07f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target, new Vector3(0.9f, 1.1f, 1), 0.07f)
                    .setEaseOutQuad()
                    .setOnComplete(() =>
                    {
                        LeanTween.scale(target, Vector3.one, 0.2f)
                            .setEaseOutElastic();
                    });
            });
    }

    //--------------------------------------------------------
    // STOP
    //--------------------------------------------------------

    public static void Stop(RectTransform target)
    {
        LeanTween.cancel(target);
    }
}