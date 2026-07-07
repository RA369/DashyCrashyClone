using System.Collections;
using UnityEngine;

public static class MovementTweenUtils
{
    //=========================================================
    // HOP
    //=========================================================
    public static void Hop(GameObject target, float height = 0.5f, float duration = 0.3f)
    {
        LeanTween.cancel(target);

        Vector3 start = target.transform.localPosition;

        LeanTween.moveLocalY(target, start.y + height, duration * 0.5f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.moveLocalY(target, start.y, duration * 0.5f)
                    .setEaseInQuad();
            });
    }

    //=========================================================
    // FLOAT
    //=========================================================
    public static LTDescr Float(GameObject target, float amplitude = 0.25f, float speed = 1f)
    {
        LeanTween.cancel(target);

        float startY = target.transform.localPosition.y;

        return LeanTween.moveLocalY(target, startY + amplitude, speed)
            .setEaseInOutSine()
            .setLoopPingPong();
    }

    //=========================================================
    // BOBBING
    //=========================================================
    public static LTDescr Bob(GameObject target, float amplitude = 0.15f, float speed = 0.5f)
    {
        LeanTween.cancel(target);

        float startY = target.transform.localPosition.y;

        return LeanTween.moveLocalY(target, startY + amplitude, speed)
            .setEaseInOutSine()
            .setLoopPingPong();
    }

    //=========================================================
    // DROP
    //=========================================================
    public static void Drop(GameObject target, float height = 3f, float duration = 0.35f)
    {
        LeanTween.cancel(target);

        Vector3 end = target.transform.localPosition;
        Vector3 start = end + Vector3.up * height;

        target.transform.localPosition = start;

        LeanTween.moveLocal(target, end, duration)
            .setEaseInQuad();
    }

    //=========================================================
    // KNOCKBACK
    //=========================================================
    public static void Knockback(GameObject target, Vector3 direction, float distance = 2f)
    {
        LeanTween.cancel(target);

        Vector3 start = target.transform.localPosition;

        LeanTween.moveLocal(target, start + direction.normalized * distance, 0.1f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.moveLocal(target, start, 0.25f)
                    .setEaseOutBack();
            });
    }

    //=========================================================
    // RECOIL
    //=========================================================
    public static void Recoil(GameObject target, Vector3 direction, float amount = 0.3f)
    {
        LeanTween.cancel(target);

        Vector3 start = target.transform.localPosition;

        LeanTween.moveLocal(target, start - direction.normalized * amount, 0.05f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.moveLocal(target, start, 0.12f)
                    .setEaseOutBack();
            });
    }

    //=========================================================
    // DASH
    //=========================================================
    public static void Dash(GameObject target, Vector3 direction, float distance = 5f, float duration = 0.2f)
    {
        LeanTween.cancel(target);

        LeanTween.moveLocal(target,
                target.transform.localPosition + direction.normalized * distance,
                duration)
            .setEaseOutExpo();
    }

    //=========================================================
    // TWEEN TO POSITION
    //=========================================================
    public static void MoveTo(GameObject target, Vector3 position, float duration = 0.5f)
    {
        LeanTween.cancel(target);

        LeanTween.moveLocal(target, position, duration)
            .setEaseInOutSine();
    }

    //=========================================================
    // SPRING
    //=========================================================
    public static void Spring(GameObject target, Vector3 position)
    {
        LeanTween.cancel(target);

        LeanTween.moveLocal(target, position, 0.6f)
            .setEaseOutElastic();
    }

    //=========================================================
    // STOP
    //=========================================================
    public static void Stop(GameObject target)
    {
        LeanTween.cancel(target);
    }


}