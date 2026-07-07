using UnityEngine;

public static class MiscTweenUtils
{
    //=========================================================
    // COIN PICKUP
    //=========================================================

    public static void CoinPickup(
        GameObject coin,
        Transform target,
        float duration = .4f,
        float jumpHeight = 1f)
    {
        LeanTween.cancel(coin);

        Vector3 start = coin.transform.position;
        Vector3 mid = start + Vector3.up * jumpHeight;

        LeanTween.move(coin, mid, duration * .4f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.move(coin, target.position, duration * .6f)
                    .setEaseInBack()
                    .setOnComplete(() =>
                    {
                        coin.SetActive(false);
                    });
            });

        LeanTween.scale(coin, Vector3.zero, duration)
            .setEaseInBack();
    }

    //=========================================================
    // MAGNET PICKUP
    //=========================================================

    public static void MagnetPickup(
        GameObject collectible,
        Transform player,
        float duration = .25f)
    {
        LeanTween.cancel(collectible);

        LeanTween.move(
            collectible,
            player.position,
            duration)
            .setEaseInQuad();

        LeanTween.scale(
            collectible,
            Vector3.zero,
            duration);
    }

    //=========================================================
    // FLOATING COLLECTIBLE
    //=========================================================

    public static LTDescr Float(
        GameObject collectible,
        float height = .4f,
        float speed = .8f)
    {
        LeanTween.cancel(collectible);

        float startY = collectible.transform.localPosition.y;

        return LeanTween.moveLocalY(
            collectible,
            startY + height,
            speed)
            .setEaseInOutSine()
            .setLoopPingPong();
    }

    //=========================================================
    // ROTATING COLLECTIBLE
    //=========================================================

    public static LTDescr Rotate(
        GameObject collectible,
        float duration = 2f)
    {
        LeanTween.cancel(collectible);

        return LeanTween.rotateAroundLocal(
            collectible,
            Vector3.up,
            360,
            duration)
            .setEaseLinear()
            .setRepeat(-1);
    }

    //=========================================================
    // SPAWN
    //=========================================================

    public static void Spawn(
        GameObject obj,
        float duration = .3f)
    {
        LeanTween.cancel(obj);

        obj.SetActive(true);

        obj.transform.localScale = Vector3.zero;

        LeanTween.scale(
            obj,
            Vector3.one,
            duration)
            .setEaseOutBack();
    }

    //=========================================================
    // POP SPAWN
    //=========================================================

    public static void PopSpawn(GameObject obj)
    {
        LeanTween.cancel(obj);

        obj.SetActive(true);

        obj.transform.localScale = Vector3.zero;

        LeanTween.scale(
            obj,
            Vector3.one * 1.2f,
            .18f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(
                    obj,
                    Vector3.one,
                    .12f)
                    .setEaseOutBack();
            });
    }

    //=========================================================
    // SCALE IN
    //=========================================================

    public static void ScaleIn(
        GameObject obj,
        float duration = .25f)
    {
        LeanTween.cancel(obj);

        obj.transform.localScale = Vector3.zero;

        LeanTween.scale(
            obj,
            Vector3.one,
            duration)
            .setEaseOutElastic();
    }

    //=========================================================
    // DESPAWN
    //=========================================================

    public static void Despawn(
        GameObject obj,
        float duration = .25f)
    {
        LeanTween.cancel(obj);

        LeanTween.scale(
            obj,
            Vector3.zero,
            duration)
            .setEaseInBack()
            .setOnComplete(() =>
            {
                obj.SetActive(false);
            });
    }

    //=========================================================
    // SCALE OUT
    //=========================================================

    public static void ScaleOut(
        GameObject obj,
        float duration = .2f)
    {
        LeanTween.cancel(obj);

        LeanTween.scale(
            obj,
            Vector3.zero,
            duration)
            .setEaseInQuad();
    }

    //=========================================================
    // DROP SPAWN
    //=========================================================

    public static void DropSpawn(
        GameObject obj,
        float height = 2f,
        float duration = .35f)
    {
        LeanTween.cancel(obj);

        Vector3 end = obj.transform.position;

        obj.transform.position = end + Vector3.up * height;
        obj.transform.localScale = Vector3.one;

        LeanTween.move(
            obj,
            end,
            duration)
            .setEaseOutBounce();
    }

    //=========================================================
    // FLOAT IN
    //=========================================================

    public static void FloatIn(
        GameObject obj,
        float offset = 2f,
        float duration = .35f)
    {
        LeanTween.cancel(obj);

        Vector3 end = obj.transform.position;

        obj.transform.position =
            end + Vector3.down * offset;

        LeanTween.move(
            obj,
            end,
            duration)
            .setEaseOutQuad();
    }

    //=========================================================
    // STOP
    //=========================================================

    public static void Stop(GameObject obj)
    {
        LeanTween.cancel(obj);
    }
}