using System.Collections;
using UnityEngine;

public static class ParticleUtils
{
    //--------------------------------------------------------
    // PLAY
    //--------------------------------------------------------

    public static void Play(ParticleSystem ps)
    {
        if (ps == null) return;

        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.Play();
    }

    //--------------------------------------------------------
    // STOP
    //--------------------------------------------------------

    public static void Stop(ParticleSystem ps)
    {
        if (ps == null) return;

        ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    //--------------------------------------------------------
    // PLAY FOR TIME
    //--------------------------------------------------------

    public static IEnumerator PlayFor(
        ParticleSystem ps,
        float duration)
    {
        if (ps == null)
            yield break;

        ps.Play();

        yield return new WaitForSeconds(duration);

        ps.Stop(true,
            ParticleSystemStopBehavior.StopEmitting);
    }

    //--------------------------------------------------------
    // DUST PUFF
    //--------------------------------------------------------

    public static void DustPuff(
        ParticleSystem dust,
        Vector3 position)
    {
        if (dust == null) return;

        dust.transform.position = position;
        dust.Play();
    }

    //--------------------------------------------------------
    // EXPLOSION
    //--------------------------------------------------------

    public static void Explosion(
        ParticleSystem explosion,
        Vector3 position)
    {
        if (explosion == null) return;

        explosion.transform.position = position;

        explosion.Stop(true,
            ParticleSystemStopBehavior.StopEmittingAndClear);

        explosion.Play();
    }

    //--------------------------------------------------------
    // SPARKS
    //--------------------------------------------------------

    public static void Sparks(
        ParticleSystem sparks,
        Vector3 position)
    {
        if (sparks == null) return;

        sparks.transform.position = position;

        sparks.Play();
    }

    //--------------------------------------------------------
    // SMOKE
    //--------------------------------------------------------

    public static IEnumerator Smoke(
        ParticleSystem smoke,
        float duration)
    {
        if (smoke == null)
            yield break;

        smoke.Play();

        yield return new WaitForSeconds(duration);

        smoke.Stop();
    }

    //--------------------------------------------------------
    // IMPACT BURST
    //--------------------------------------------------------

    public static void Impact(
        ParticleSystem impact,
        Vector3 position,
        Vector3 normal)
    {
        if (impact == null) return;

        impact.transform.position = position;
        impact.transform.forward = normal;

        impact.Play();
    }

    //--------------------------------------------------------
    // TRAIL
    //--------------------------------------------------------

    public static void EnableTrail(
        ParticleSystem trail)
    {
        if (trail == null) return;

        trail.Play();
    }

    public static void DisableTrail(
        ParticleSystem trail)
    {
        if (trail == null) return;

        trail.Stop(true,
            ParticleSystemStopBehavior.StopEmitting);
    }

    //--------------------------------------------------------
    // CONFETTI
    //--------------------------------------------------------

    public static void Confetti(
        ParticleSystem confetti)
    {
        if (confetti == null) return;

        confetti.Stop(true,
            ParticleSystemStopBehavior.StopEmittingAndClear);

        confetti.Play();
    }

    //--------------------------------------------------------
    // FIRE
    //--------------------------------------------------------

    public static void StartFire(
        ParticleSystem fire)
    {
        if (fire == null) return;

        fire.Play();
    }

    public static void StopFire(
        ParticleSystem fire)
    {
        if (fire == null) return;

        fire.Stop(true,
            ParticleSystemStopBehavior.StopEmitting);
    }

    //--------------------------------------------------------
    // SNOW
    //--------------------------------------------------------

    public static void StartSnow(
        ParticleSystem snow)
    {
        if (snow == null) return;

        snow.Play();
    }

    public static void StopSnow(
        ParticleSystem snow)
    {
        if (snow == null) return;

        snow.Stop(true,
            ParticleSystemStopBehavior.StopEmitting);
    }

    //--------------------------------------------------------
    // MAGIC BURST
    //--------------------------------------------------------

    public static void Magic(
        ParticleSystem magic,
        Vector3 position)
    {
        if (magic == null) return;

        magic.transform.position = position;

        magic.Stop(true,
            ParticleSystemStopBehavior.StopEmittingAndClear);

        magic.Play();
    }

    //--------------------------------------------------------
    // PLAY ALL
    //--------------------------------------------------------

    public static void PlayAll(params ParticleSystem[] particles)
    {
        foreach (ParticleSystem ps in particles)
        {
            if (ps != null)
                ps.Play();
        }
    }

    //--------------------------------------------------------
    // STOP ALL
    //--------------------------------------------------------

    public static void StopAll(params ParticleSystem[] particles)
    {
        foreach (ParticleSystem ps in particles)
        {
            if (ps != null)
            {
                ps.Stop(true,
                    ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }

    //--------------------------------------------------------
    // EMIT BURST
    //--------------------------------------------------------

    public static void Emit(
        ParticleSystem ps,
        int count)
    {
        if (ps == null) return;

        ps.Emit(count);
    }

    //--------------------------------------------------------
    // RESTART
    //--------------------------------------------------------

    public static void Restart(
        ParticleSystem ps)
    {
        if (ps == null) return;

        ps.Stop(true,
            ParticleSystemStopBehavior.StopEmittingAndClear);

        ps.Play();
    }
}