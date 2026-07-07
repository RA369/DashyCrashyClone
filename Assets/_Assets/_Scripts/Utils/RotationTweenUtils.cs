using UnityEngine;

public static class RotationTweenUtils
{
    //-------------------------------------------------------
    // SPIN
    //-------------------------------------------------------

    public static void Spin(GameObject target, float degrees = 360f, float duration = 1f)
    {
        LeanTween.cancel(target);

        LeanTween.rotateAroundLocal(
            target,
            Vector3.up,
            degrees,
            duration)
            .setEaseLinear();
    }

    public static LTDescr SpinLoop(GameObject target, float duration = 2f)
    {
        LeanTween.cancel(target);

        return LeanTween.rotateAroundLocal(
            target,
            Vector3.up,
            360f,
            duration)
            .setEaseLinear()
            .setRepeat(-1);
    }

    //-------------------------------------------------------
    // SHAKE ROTATION
    //-------------------------------------------------------

    public static void Shake(GameObject target,
        float strength = 8f,
        float duration = 0.2f)
    {
        LeanTween.cancel(target);

        Vector3 start = target.transform.localEulerAngles;

        LeanTween.rotateLocal(
            target,
            start + Random.insideUnitSphere * strength,
            0.03f)
            .setLoopPingPong(Mathf.CeilToInt(duration / 0.06f))
            .setOnComplete(() =>
            {
                target.transform.localEulerAngles = start;
            });
    }

    //-------------------------------------------------------
    // WOBBLE
    //-------------------------------------------------------

    public static void Wobble(GameObject target)
    {
        LeanTween.cancel(target);

        Vector3 start = target.transform.localEulerAngles;

        LeanTween.rotateLocal(
            target,
            start + new Vector3(0, 0, -10),
            0.08f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.rotateLocal(
                    target,
                    start + new Vector3(0, 0, 10),
                    0.08f)
                    .setEaseOutQuad()
                    .setOnComplete(() =>
                    {
                        LeanTween.rotateLocal(
                            target,
                            start,
                            0.2f)
                            .setEaseOutElastic();
                    });
            });
    }

    //-------------------------------------------------------
    // TILT
    //-------------------------------------------------------

    public static void Tilt(GameObject target,
        Vector3 euler,
        float duration = 0.15f)
    {
        LeanTween.cancel(target);

        LeanTween.rotateLocal(
            target,
            euler,
            duration)
            .setEaseOutQuad();
    }

    public static void ResetTilt(GameObject target,
        float duration = 0.15f)
    {
        LeanTween.rotateLocal(
            target,
            Vector3.zero,
            duration)
            .setEaseOutQuad();
    }

    //-------------------------------------------------------
    // RECOIL ROTATION
    //-------------------------------------------------------

    public static void Recoil(GameObject target,
        Vector3 axis,
        float angle = 15f)
    {
        LeanTween.cancel(target);

        Vector3 start = target.transform.localEulerAngles;

        LeanTween.rotateLocal(
            target,
            start + axis.normalized * angle,
            0.05f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.rotateLocal(
                    target,
                    start,
                    0.12f)
                    .setEaseOutBack();
            });
    }

    //-------------------------------------------------------
    // CONTINUOUS SWAY
    //-------------------------------------------------------

    public static LTDescr Sway(GameObject target,
        float angle = 8f,
        float speed = 0.8f)
    {
        LeanTween.cancel(target);

        return LeanTween.rotateLocal(
            target,
            new Vector3(0, 0, angle),
            speed)
            .setEaseInOutSine()
            .setLoopPingPong();
    }

    //-------------------------------------------------------
    // STOP
    //-------------------------------------------------------

    public static void Stop(GameObject target)
    {
        LeanTween.cancel(target);
    }
}