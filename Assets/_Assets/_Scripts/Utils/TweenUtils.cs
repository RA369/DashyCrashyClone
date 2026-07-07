using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class TweenUtils
{
    public static void PlayJelly(RectTransform rect)
    {
        LeanTween.cancel(rect);

        rect.localScale = Vector3.one;

        LeanTween.scale(rect, new Vector3(1.35f, 0.65f, 1f), 0.06f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(rect, new Vector3(0.85f, 1.2f, 1f), 0.07f)
                    .setEaseOutQuad()
                    .setOnComplete(() =>
                    {
                        LeanTween.scale(rect, Vector3.one, 0.25f)
                            .setEaseOutElastic();
                    });
            });
    }

    //>>> [IMAGE & TEXT]
    #region FLASH
    public static void Flash(Image image, Color flashColor, float duration = 0.15f)
    {
        Color original = image.color;

        LeanTween.value(image.gameObject, original, flashColor, duration)
            .setOnUpdate((Color c) => image.color = c)
            .setOnComplete(() =>
            {
                LeanTween.value(image.gameObject, flashColor, original, duration)
                    .setOnUpdate((Color c) => image.color = c);
            });
    }

    public static void Flash(TMP_Text text, Color flashColor, float duration = 0.15f)
    {
        Color original = text.color;

        LeanTween.value(text.gameObject, original, flashColor, duration)
            .setOnUpdate((Color c) => text.color = c)
            .setOnComplete(() =>
            {
                LeanTween.value(text.gameObject, flashColor, original, duration)
                    .setOnUpdate((Color c) => text.color = c);
            });
    }

    #endregion

    #region COLOR
    public static void TweenToColor(Image image, Color targetColor, float duration = 0.2f)
    {
        LeanTween.cancel(image.gameObject);

        LeanTween.value(image.gameObject, image.color, targetColor, duration)
            .setOnUpdate((Color c) => image.color = c)
            .setEaseOutQuad();
    }

    public static void TweenToColor(TMP_Text text, Color targetColor, float duration = 0.2f)
    {
        LeanTween.cancel(text.gameObject);

        LeanTween.value(text.gameObject, text.color, targetColor, duration)
            .setOnUpdate((Color c) => text.color = c)
            .setEaseOutQuad();
    }

    #endregion


    //>>> [SKYBOX]
    #region FLASH
    public static bool isFlashing = false;
    public static void FlashSkybox(GameObject owner, Color flashColor, float duration = 0.5f)
    {
        if (isFlashing) return;
        isFlashing = true;
        Material skybox = RenderSettings.skybox;
        Color original = skybox.GetColor("_Tint");
        //LeanTween.cancel(owner);
        LeanTween.value(owner, original, flashColor, duration)
            .setEaseOutQuad()
            .setOnUpdate((Color c) => skybox.SetColor("_Tint", c))
            .setOnComplete(() =>
            {
                LeanTween.value(owner, flashColor, original, duration)
                .setEaseOutQuad()
                .setOnUpdate((Color c) => skybox.SetColor("_Tint", c))
                .setOnComplete(() => { isFlashing = false; });
            });
    }
    #endregion

    #region COLOR
    public static void TweenSkyboxColor(GameObject owner, Color targetColor, float duration = 0.5f)
    {
        Material skybox = RenderSettings.skybox;
        Color original = skybox.GetColor("_Tint");
        LeanTween.cancel(owner);
        LeanTween.value(owner, original, targetColor, duration)
            .setEaseOutQuad()
            .setOnUpdate((Color c) => skybox.SetColor("_Tint", c));
    }
    #endregion

    #region INFO
    public static void GetSkyboxDetail()
    {
        Material sky = RenderSettings.skybox;

        foreach (
            string name in new[]
            {
                "_Tint",
                "_SkyTint",
                "_Exposure",
                "_Color"
            }
        )
        {
            //Debug.Log($"{name} : {sky.HasProperty(name)}");
        }
    }
    #endregion

    public static void CamShake()
    {
        /**************
* Camera Shake
**************/

        float shakeAmt = 1 * 0.2f; // the degrees to shake the camera
        float shakePeriodTime = 0.42f; // The period of each shake
        float dropOffTime = 1.6f; // How long it takes the shaking to settle down to nothing
        LTDescr shakeTween = LeanTween.rotateAroundLocal(Camera.main.gameObject, Vector3.right, shakeAmt, shakePeriodTime)
        .setEase(LeanTweenType.easeShake) // this is a special ease that is good for shaking
        .setLoopClamp()
        .setRepeat(-1);

        // Slow the camera shake down to zero
        LeanTween.value(Camera.main.gameObject, shakeAmt, 0f, dropOffTime).setOnUpdate(
            (float val) =>
            {
                shakeTween.setTo(Vector3.right * val);
            }
        ).setEase(LeanTweenType.easeOutQuad);
    }

    // --------------------------------------------------------
    // POP
    // --------------------------------------------------------
    public static void Pop(GameObject target, float scale = 1.2f, float time = 0.15f)
    {
        LeanTween.cancel(target);

        target.transform.localScale = Vector3.one;

        LeanTween.scale(target, Vector3.one * scale, time * 0.5f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target, Vector3.one, time * 0.5f)
                    .setEaseInQuad();
            });
    }

    // --------------------------------------------------------
    // PUNCH SCALE
    // --------------------------------------------------------
    public static void Punch(GameObject target, float amount = 0.25f)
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

    // --------------------------------------------------------
    // JELLY
    // --------------------------------------------------------
    public static void Jelly(GameObject target)
    {
        LeanTween.cancel(target);

        target.transform.localScale = Vector3.one;

        LeanTween.scale(target,
            new Vector3(1.25f, 0.75f, 1),
            0.08f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target,
                    new Vector3(0.85f, 1.15f, 1),
                    0.08f)
                    .setEaseOutQuad()
                    .setOnComplete(() =>
                    {
                        LeanTween.scale(target,
                            Vector3.one,
                            0.2f)
                            .setEaseOutElastic();
                    });
            });
    }

    // --------------------------------------------------------
    // BOUNCE
    // --------------------------------------------------------
    public static void Bounce(GameObject target, float height = 40f)
    {
        RectTransform rt = target.GetComponent<RectTransform>();

        if (rt == null)
            return;

        float start = rt.anchoredPosition.y;

        LeanTween.moveLocalY(target, start + height, 0.2f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.moveLocalY(target, start, 0.25f)
                    .setEaseOutBounce();
            });
    }

    // --------------------------------------------------------
    // OVERSHOOT
    // --------------------------------------------------------
    public static void Overshoot(GameObject target, float scale = 1.4f)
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

    public static void Inflate(
        Transform t,
        Vector3 target,
        float duration,
        Vector3 originalPosition)
    {
        //LeanTween.cancel(t.gameObject);

        LeanTween.move(
            t.gameObject,
            target,
            duration * 0.5f)
            .setEaseOutBack()
            .setOnComplete(() =>
            {
                LeanTween.move(
                    t.gameObject,
                    originalPosition,
                    duration * 0.5f)
                    .setEaseOutBounce()
                    .setOnComplete(() =>
                    {
                    });
            });
    }

    // --------------------------------------------------------
    // ELASTIC SCALE
    // --------------------------------------------------------
    public static void Elastic(GameObject target, float scale = 1.3f)
    {
        LeanTween.cancel(target);

        target.transform.localScale = Vector3.zero;

        LeanTween.scale(target, Vector3.one * scale, 0.35f)
            .setEaseOutElastic()
            .setOnComplete(() =>
            {
                LeanTween.scale(target, Vector3.one, 0.15f);
            });
    }

    // --------------------------------------------------------
    // PULSE
    // --------------------------------------------------------
    public static LTDescr Pulse(GameObject target, float amount = 0.1f, float speed = 0.5f)
    {
        LeanTween.cancel(target);

        return LeanTween.scale(target,
                Vector3.one * (1f + amount),
                speed)
            .setEaseInOutSine()
            .setLoopPingPong();
    }

    public static void StopPulse(GameObject target)
    {
        LeanTween.cancel(target);
        target.transform.localScale = Vector3.one;
    }

    // --------------------------------------------------------
    // WOBBLE
    // --------------------------------------------------------
    public static void Wobble(GameObject target)
    {
        LeanTween.cancel(target);

        target.transform.localScale = Vector3.one;

        LeanTween.scale(target,
            new Vector3(1.15f, 0.9f, 1),
            0.07f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(target,
                    new Vector3(0.9f, 1.1f, 1),
                    0.07f)
                    .setEaseOutQuad()
                    .setOnComplete(() =>
                    {
                        LeanTween.scale(target,
                            Vector3.one,
                            0.2f)
                            .setEaseOutElastic();
                    });
            });
    }
}
