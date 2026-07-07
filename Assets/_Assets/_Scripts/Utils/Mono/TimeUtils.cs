using System.Collections;
using UnityEngine;

public class TimeUtils : MonoBehaviour
{
    private static TimeUtils instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //--------------------------------------------------------
    // HIT STOP
    //--------------------------------------------------------

    public static void HitStop(float duration = .08f)
    {
        if (instance == null)
            return;

        instance.StartCoroutine(HitStopRoutine(duration));
    }

    private static IEnumerator HitStopRoutine(float duration)
    {
        float original = Time.timeScale;

        Time.timeScale = 0;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = original;
    }

    //--------------------------------------------------------
    // FRAME PAUSE
    //--------------------------------------------------------

    public static void FramePause(int frames = 2)
    {
        if (instance == null)
            return;

        instance.StartCoroutine(FramePauseRoutine(frames));
    }

    private static IEnumerator FramePauseRoutine(int frames)
    {
        float original = Time.timeScale;

        Time.timeScale = 0;

        for (int i = 0; i < frames; i++)
            yield return null;

        Time.timeScale = original;
    }

    //--------------------------------------------------------
    // SLOW MOTION
    //--------------------------------------------------------

    public static void SlowMotion(
        float scale = .25f,
        float duration = .5f)
    {
        if (instance == null)
            return;

        instance.StartCoroutine(SlowMotionRoutine(scale, duration));
    }

    private static IEnumerator SlowMotionRoutine(
        float scale,
        float duration)
    {
        float original = Time.timeScale;

        Time.timeScale = scale;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = original;
    }

    //--------------------------------------------------------
    // TWEEN TIME SCALE
    //--------------------------------------------------------

    public static void TweenTimeScale(
        float target,
        float duration)
    {
        if (instance == null)
            return;

        LeanTween.value(
            instance.gameObject,
            Time.timeScale,
            target,
            duration)
            .setIgnoreTimeScale(true)
            .setOnUpdate(v =>
            {
                Time.timeScale = v;
            });
    }

    //--------------------------------------------------------
    // RESET TIME
    //--------------------------------------------------------

    public static void ResetTime(float duration = .25f)
    {
        TweenTimeScale(1f, duration);
    }

    //--------------------------------------------------------
    // PAUSE
    //--------------------------------------------------------

    public static void Pause()
    {
        Time.timeScale = 0;
    }

    //--------------------------------------------------------
    // RESUME
    //--------------------------------------------------------

    public static void Resume()
    {
        Time.timeScale = 1;
    }

    //--------------------------------------------------------
    // CUSTOM TIME SCALE
    //--------------------------------------------------------

    public static void SetTimeScale(float value)
    {
        Time.timeScale = Mathf.Max(0, value);
    }

    //--------------------------------------------------------
    // WAIT REALTIME
    //--------------------------------------------------------

    public static IEnumerator WaitRealtime(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
    }

    //--------------------------------------------------------
    // WAIT SCALED
    //--------------------------------------------------------

    public static IEnumerator WaitScaled(float seconds)
    {
        yield return new WaitForSeconds(seconds);
    }
}