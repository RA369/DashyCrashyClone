using UnityEngine;

class CameraAnimator : MonoBehaviour
{
    [Header("Animators")]
    [SerializeField] private Animator Camera;
    [SerializeField] public ParticleSystem windLines;
    [SerializeField] public ParticleSystem speedLines;
    [SerializeField] public ParticleSystem cSpeedLines;

    public void SetEmissionRate(ParticleSystem ps, float rate)
    {
        var emission = ps.emission;
        emission.rateOverTime = rate;
    }

    public void Boost()
    {
        Camera.SetTrigger("Boost");
        speedLines.Play();
        SetEmissionRate(speedLines, 10);
    }
    public void Boost2()
    {
        Camera.SetTrigger("Boost2");
        speedLines.Play();
        SetEmissionRate(speedLines, 15);
    }
    public void Boost3()
    {
        Camera.SetTrigger("Boost3");
        speedLines.Play();
        windLines.Play();
        cSpeedLines.Play();
        SetEmissionRate(speedLines, 25);
        SetEmissionRate(windLines, 45);
        SetEmissionRate(cSpeedLines, 5);
    }
    public void Boost4()
    {
        Camera.SetTrigger("Boost4");
        speedLines.Play();
        windLines.Play();
        SetEmissionRate(speedLines, 25);
        SetEmissionRate(windLines, 100);
        SetEmissionRate(cSpeedLines, 15);
    }

    public void Menu()
    {
        Camera.SetTrigger("Menu");
        speedLines.Play();
    }

    public void Steady()
    {
        Camera.SetTrigger("Steady");
        speedLines.Stop();
        windLines.Stop();
        cSpeedLines.Stop();
    }

}