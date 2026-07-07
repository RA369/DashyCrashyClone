using System.Collections;
using UnityEngine;

public class CarParticles : MonoBehaviour
{
    [SerializeField] private float effectDuration = 1.5f;

    [Header("Indicators")]
    [SerializeField] private ParticleSystem leftRearIndicator;
    [SerializeField] private ParticleSystem rightRearIndicator;
    [SerializeField] private ParticleSystem leftFrontIndicator;
    [SerializeField] private ParticleSystem rightFrontIndicator;

    [Header("Lines")]
    [SerializeField] private ParticleSystem Speedlines;
    [SerializeField] private ParticleSystem WindLines;

    [Header("Tire Smoke")]
    [SerializeField] private ParticleSystem backTireSmoke_fleft;
    [SerializeField] private ParticleSystem backTireSmoke_bleft;
    [SerializeField] private ParticleSystem backTireSmoke_fright;
    [SerializeField] private ParticleSystem backTireSmoke_bright;

    [Header("Tire Marks")]
    [SerializeField] private TrailRenderer TireMarks_fleft;
    [SerializeField] private TrailRenderer TireMarks_bleft;
    [SerializeField] private TrailRenderer TireMarks_fright;
    [SerializeField] private TrailRenderer TireMarks_bright;

    [Header("Sparks")]
    [SerializeField] private ParticleSystem spark_left;
    [SerializeField] private ParticleSystem spark_right;

    [SerializeField] private float nitroDuration = 3f;


    private void TriggerEdgeEffect(int direction)
    {
        if (direction < 0)
        {
            //Debug.Log("Hit Right Boundary");
            spark_right.Play();
        }
        else if (direction > 0)
        {
            //Debug.Log("Hit Left Boundary");
            spark_left.Play();
        }
    }

    private IEnumerator PlayParticleForTime_Left()
    {
        leftFrontIndicator.Play();
        leftRearIndicator.Play();

        backTireSmoke_fleft.Play();
        backTireSmoke_fright.Play();
        backTireSmoke_bleft.Play();
        backTireSmoke_bright.Play();

        TireMarks_fleft.emitting = true;
        TireMarks_bleft.emitting = true;
        TireMarks_fright.emitting = true;
        TireMarks_bright.emitting = true;

        // ShowTrail = true;
        // trail.emitting = true;

        yield return new WaitForSeconds(effectDuration);

        leftFrontIndicator.Stop();
        leftRearIndicator.Stop();

        backTireSmoke_fleft.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        backTireSmoke_fright.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        backTireSmoke_bleft.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        backTireSmoke_bright.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        TireMarks_fleft.emitting = false;
        TireMarks_bleft.emitting = false;
        TireMarks_fright.emitting = false;
        TireMarks_bright.emitting = false;

        // ShowTrail = false;
        // trail.emitting = false;
    }

    private IEnumerator PlayParticleForTime_Right()
    {
        rightFrontIndicator.Play();
        rightRearIndicator.Play();

        backTireSmoke_fleft.Play();
        backTireSmoke_fright.Play();
        backTireSmoke_bleft.Play();
        backTireSmoke_bright.Play();

        TireMarks_fleft.emitting = true;
        TireMarks_bleft.emitting = true;
        TireMarks_fright.emitting = true;
        TireMarks_bright.emitting = true;

        yield return new WaitForSeconds(effectDuration);

        rightFrontIndicator.Stop();
        rightRearIndicator.Stop();

        backTireSmoke_fleft.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        backTireSmoke_fright.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        backTireSmoke_bleft.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        backTireSmoke_bright.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        TireMarks_fleft.emitting = false;
        TireMarks_bleft.emitting = false;
        TireMarks_fright.emitting = false;
        TireMarks_bright.emitting = false;
    }

    private System.Collections.IEnumerator PlayAllIndicators()
    {
        leftFrontIndicator.Play();
        leftRearIndicator.Play();
        rightFrontIndicator.Play();
        rightRearIndicator.Play();

        yield return new WaitForSeconds(effectDuration);

        leftFrontIndicator.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        leftRearIndicator.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        rightFrontIndicator.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        rightRearIndicator.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private System.Collections.IEnumerator Boost()
    {
        Speedlines.Play();
        WindLines.Play();

        yield return new WaitForSeconds(nitroDuration);

        Speedlines.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        WindLines.Stop(true, ParticleSystemStopBehavior.StopEmitting);

    }

}