using System.Collections;
using UnityEngine;

public static class SpriteTweenUtils
{
    #region Flicker

    /// <summary>
    /// Random alpha flicker.
    /// </summary>
    public static IEnumerator Flicker(SpriteRenderer sprite, float duration = 0.25f)
    {
        Color c = sprite.color;

        float timer = 0;

        while (timer < duration)
        {
            c.a = Random.Range(0.3f, 1f);
            sprite.color = c;

            timer += Time.deltaTime;

            yield return null;
        }

        c.a = 1;
        sprite.color = c;
    }

    #endregion

    //------------------------------------------------------------

    #region Blink

    public static LTDescr Blink(SpriteRenderer sprite,
        float interval = .08f)
    {
        return LeanTween.value(sprite.gameObject, 1f, 0f, interval)
            .setLoopPingPong()
            .setRepeat(-1)
            .setOnUpdate(v =>
            {
                Color c = sprite.color;
                c.a = v;
                sprite.color = c;
            });
    }

    public static void StopBlink(SpriteRenderer sprite)
    {
        LeanTween.cancel(sprite.gameObject);

        Color c = sprite.color;
        c.a = 1;
        sprite.color = c;
    }

    #endregion

    //------------------------------------------------------------

    #region Ghost Trail

    public static IEnumerator GhostTrail(
        SpriteRenderer original,
        float duration = .5f,
        float spawnInterval = .05f,
        float fadeTime = .3f)
    {
        float timer = 0;

        while (timer < duration)
        {
            GameObject ghost =
                new GameObject("Ghost");

            ghost.transform.position =
                original.transform.position;

            ghost.transform.rotation =
                original.transform.rotation;

            ghost.transform.localScale =
                original.transform.localScale;

            SpriteRenderer sr =
                ghost.AddComponent<SpriteRenderer>();

            sr.sprite = original.sprite;
            sr.flipX = original.flipX;
            sr.flipY = original.flipY;

            sr.sortingLayerID =
                original.sortingLayerID;

            sr.sortingOrder =
                original.sortingOrder - 1;

            sr.color = original.color;

            LeanTween.value(
                ghost,
                1,
                0,
                fadeTime)
                .setOnUpdate(v =>
                {
                    Color c = sr.color;
                    c.a = v;
                    sr.color = c;
                })
                .setOnComplete(() =>
                {
                    Object.Destroy(ghost);
                });

            timer += spawnInterval;

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    #endregion

    //------------------------------------------------------------

    #region Sprite Swap

    public static IEnumerator Swap(
        SpriteRenderer renderer,
        Sprite newSprite,
        float duration)
    {
        Sprite old = renderer.sprite;

        renderer.sprite = newSprite;

        yield return new WaitForSeconds(duration);

        renderer.sprite = old;
    }

    #endregion

    //------------------------------------------------------------

    #region Stretch

    public static void Stretch(
        GameObject target,
        float x = 1.2f,
        float y = .8f)
    {
        LeanTween.cancel(target);

        target.transform.localScale = Vector3.one;

        LeanTween.scale(
            target,
            new Vector3(x, y, 1),
            .08f)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.scale(
                    target,
                    Vector3.one,
                    .15f)
                    .setEaseOutBack();
            });
    }

    #endregion

    //------------------------------------------------------------

    public static void Stop(GameObject target)
    {
        LeanTween.cancel(target);
    }
}