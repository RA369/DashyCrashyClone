using UnityEngine;

public static class TrailUtils
{
    //--------------------------------------------------------
    // ENABLE
    //--------------------------------------------------------

    public static void Enable(TrailRenderer trail)
    {
        if (trail == null)
            return;

        trail.Clear();
        trail.emitting = true;
    }

    //--------------------------------------------------------
    // DISABLE
    //--------------------------------------------------------

    public static void Disable(TrailRenderer trail)
    {
        if (trail == null)
            return;

        trail.emitting = false;
    }

    //--------------------------------------------------------
    // CLEAR
    //--------------------------------------------------------

    public static void Clear(TrailRenderer trail)
    {
        if (trail == null)
            return;

        trail.Clear();
    }

    //--------------------------------------------------------
    // DASH TRAIL
    //--------------------------------------------------------

    public static void Dash(
        TrailRenderer trail,
        float duration = .35f)
    {
        if (trail == null)
            return;

        trail.Clear();

        trail.emitting = true;

        LeanTween.delayedCall(
            trail.gameObject,
            duration,
            () =>
            {
                trail.emitting = false;
            });
    }

    //--------------------------------------------------------
    // WEAPON TRAIL
    //--------------------------------------------------------

    public static void WeaponSwing(
        TrailRenderer trail)
    {
        if (trail == null)
            return;

        trail.Clear();
        trail.emitting = true;
    }

    public static void EndWeaponSwing(
        TrailRenderer trail)
    {
        if (trail == null)
            return;

        trail.emitting = false;
    }

    //--------------------------------------------------------
    // MOTION TRAIL
    //--------------------------------------------------------

    public static void MotionTrail(
        TrailRenderer trail,
        bool enable)
    {
        if (trail == null)
            return;

        trail.emitting = enable;

        if (enable)
            trail.Clear();
    }

    //--------------------------------------------------------
    // PARTICLE TRAIL
    //--------------------------------------------------------

    public static void ParticleTrail(
        ParticleSystem trail,
        bool enable)
    {
        if (trail == null)
            return;

        if (enable)
        {
            trail.Play();
        }
        else
        {
            trail.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting);
        }
    }

    //--------------------------------------------------------
    // BOOST
    //--------------------------------------------------------

    public static void BoostTrail(
        TrailRenderer trail,
        float width = .8f,
        float time = .5f)
    {
        if (trail == null)
            return;

        trail.Clear();

        trail.startWidth = width;
        trail.endWidth = 0;

        trail.time = time;

        trail.emitting = true;
    }

    //--------------------------------------------------------
    // GHOST TRAIL
    //--------------------------------------------------------

    public static void GhostTrail(
        TrailRenderer trail)
    {
        if (trail == null)
            return;

        trail.Clear();

        trail.startColor = Color.white;

        Color end = Color.white;
        end.a = 0;

        trail.endColor = end;

        trail.emitting = true;
    }

    //--------------------------------------------------------
    // FADE OUT
    //--------------------------------------------------------

    public static void FadeOut(
        TrailRenderer trail,
        float duration = .4f)
    {
        if (trail == null)
            return;

        Gradient start = trail.colorGradient;

        Color startColor = start.colorKeys[0].color;

        LeanTween.value(
            trail.gameObject,
            1,
            0,
            duration)
            .setOnUpdate(a =>
            {
                Gradient g = new Gradient();

                Color c = startColor;

                c.a = a;

                g.SetKeys(
                    new GradientColorKey[]
                    {
                        new(c,0),
                        new(c,1)
                    },
                    new GradientAlphaKey[]
                    {
                        new(a,0),
                        new(0,1)
                    });

                trail.colorGradient = g;
            })
            .setOnComplete(() =>
            {
                trail.emitting = false;
            });
    }

    //--------------------------------------------------------
    // STOP ALL
    //--------------------------------------------------------

    public static void Stop(
        TrailRenderer trail,
        ParticleSystem particles)
    {
        Disable(trail);

        if (particles != null)
        {
            particles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting);
        }
    }
}