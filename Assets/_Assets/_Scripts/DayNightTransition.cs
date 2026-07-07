using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class DayNightTransition : MonoBehaviour
{
    [SerializeField] private EventSO crashEvent;
    [SerializeField] private EventSO reCrashEvent;

    [SerializeField] private RectTransform leftGlass;
    [SerializeField] private RectTransform righGlass;

    [SerializeField] private RectTransform K;
    [SerializeField] private RectTransform O;
    [SerializeField] private RectTransform ex;

    [SerializeField] private RectTransform Game;//-243 //-2222
    [SerializeField] private RectTransform Over;//176 //2222
    [SerializeField] private RectTransform Game_shade;
    [SerializeField] private RectTransform Over_shade;
    [SerializeField] private RectTransform go_score;//-21.1 //-250

    [SerializeField] private Image g_panel;
    [SerializeField] private Image o_panel;
    [SerializeField] private Image s_panel;


    [Header("Sky")]
    [SerializeField] private Material skyboxMaterial;
    [SerializeField] private string exposureProperty = "_Exposure";

    [Header("Lighting")]
    [SerializeField] private Light sunLight;

    [Header("Sun / Moon")]
    [SerializeField] private Transform sPivot;
    [SerializeField] private Transform mPivot;
    [SerializeField] private float transitionDuration = 3f;

    [Header("Post Processing (Optional)")]
    [SerializeField] private Volume volume;

    private ColorAdjustments colorAdjustments;

    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private CinemachineImpulseSource source;
    private CinemachineBasicMultiChannelPerlin noise;

    void OnEnable()
    {
        reCrashEvent.OnEventRaised += GentleCrashed;
        crashEvent.OnEventRaised += Crashed;
    }

    void OnDisable()
    {
        reCrashEvent.OnEventRaised -= GentleCrashed;
        crashEvent.OnEventRaised -= Crashed;
    }

    void GentleCrashed()
    {
        Pulse();
        Flash();
        GentleCamShake();
    }

    void Crashed()
    {
        Pulse();
        Flash();
        CamShake();

        GameOverScreen_Start();
    }

    public void KO()
    {
        StartCoroutine(KORoutine());
    }
    IEnumerator KORoutine()
    {
        ScreenFXUtils.MoveImage(K, new Vector2(1111, 0));
        ScreenFXUtils.MoveImage(O, new Vector2(-1171, 0));
        ScreenFXUtils.MoveImage(ex, new Vector2(-967, 0));

        yield return new WaitForSeconds(.1f);

        ScreenFXUtils.MoveImage(leftGlass, new Vector2(1460, 0));
        ScreenFXUtils.MoveImage(righGlass, new Vector2(-1460, 0));

        StartCoroutine(closeCrashed());
    }
    IEnumerator closeCrashed()
    {
        yield return new WaitForSeconds(.5f);

        ScreenFXUtils.MoveImage(leftGlass, new Vector2(0, 0));
        ScreenFXUtils.MoveImage(righGlass, new Vector2(100, 0));

        yield return new WaitForSeconds(1f);

        ScreenFXUtils.MoveImage(K, new Vector2(-2445, 0));
        ScreenFXUtils.MoveImage(O, new Vector2(2445, 0));
        ScreenFXUtils.MoveImage(ex, new Vector2(2445, 0));

    }

    private void Awake()
    {
        foreach (GameObject cloud in clouds)
        {
            originalPositions[cloud.transform] = cloud.transform.position;
        }

        if (volume != null) volume.profile.TryGet(out colorAdjustments);

        noise = cinemachineCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();
    }

    [ContextMenu("Day → Dusk")]
    public void DayToDusk()
    {
        DayToDusk(transitionDuration);
    }

    [ContextMenu("Dusk → Night")]
    public void DuskToNight()
    {
        DuskToNight(transitionDuration);
    }

    [ContextMenu("Night → Dawn")]
    public void NightToDawn()
    {
        NightToDawn(transitionDuration);
    }

    [ContextMenu("Dawn → Day")]
    public void DawnToDay()
    {
        DawnToDay(transitionDuration);
    }

    [ContextMenu("GameOver")]
    public void GameOverScreen_Start()
    {
        Fill(g_panel, 1, .21f);
        Fill(o_panel, 1, .21f);
        Fill(s_panel, 1, .21f);

        MoveImage(Game, new Vector2(-243, 0));
        MoveImage(Game_shade, new Vector2(-243, 0));

        MoveImage(Over, new Vector2(176, 0));
        MoveImage(Over_shade, new Vector2(176, 0));

        MoveImage(go_score, new Vector2(0, -21.1f));
    }

    public void GameOverScreen_End()
    {
        Fill(g_panel, 0, .21f);
        Fill(o_panel, 0, .21f);
        Fill(s_panel, 0, .21f);

        MoveImage(Game, new Vector2(-2222, 0));
        MoveImage(Game_shade, new Vector2(-243, 0));

        MoveImage(Over, new Vector2(2222, 0));
        MoveImage(Over_shade, new Vector2(176, 0));
        MoveImage(go_score, new Vector2(0, -249f));
    }


    #region Day -> Dusk

    public void DayToDusk(float duration = 5f)
    {
        TweenSkyExposure(1.3f, 0.8f, duration);

        TweenLightIntensity(1.2f, 0.6f, duration);

        TweenUtils.TweenSkyboxColor(gameObject, new Color(1f, 0.57f, 0f), duration);

        TweenLightColor(
            Color.white,
            new Color(1f, 0.62f, 0.35f),
            duration);

        TweenAmbient(
            RenderSettings.ambientLight,
            new Color(.55f, .42f, .35f),
            duration);

        TweenFog(
            RenderSettings.fogColor,
            new Color(.82f, .48f, .32f),
            duration);

        RotateSun(-50f, 60f, duration);
        RotateMoon(0f, 50f, duration);

        TweenExposure(0f, -.3f, duration);
    }

    #endregion

    #region Dusk -> Night

    public void DuskToNight(float duration = 5f)
    {
        TweenSkyExposure(.8f, .2f, duration);

        TweenLightIntensity(.6f, .12f, duration);

        TweenUtils.TweenSkyboxColor(gameObject, new Color(.10f, .17f, .32f), duration);

        TweenLightColor(
            new Color(1f, .62f, .35f),
            new Color(.45f, .55f, .8f),
            duration);

        TweenAmbient(
            RenderSettings.ambientLight,
            new Color(.08f, .1f, .18f),
            duration);

        TweenFog(
            RenderSettings.fogColor,
            new Color(.05f, .08f, .16f),
            duration);

        RotateSun(60f, 180f, duration);
        RotateMoon(50f, 150f, duration);

        TweenExposure(-.3f, -.8f, duration);
    }

    #endregion

    #region Night -> Dawn

    public void NightToDawn(float duration = 5f)
    {
        TweenSkyExposure(.2f, .7f, duration);

        TweenLightIntensity(.12f, .55f, duration);

        TweenUtils.TweenSkyboxColor(gameObject, new Color(1f, .85f, .4f), duration);

        TweenLightColor(
            new Color(.45f, .55f, .8f),
            new Color(1f, .55f, .35f),
            duration);

        TweenAmbient(
            RenderSettings.ambientLight,
            new Color(.45f, .35f, .3f),
            duration);

        TweenFog(
            RenderSettings.fogColor,
            new Color(.8f, .55f, .42f),
            duration);

        RotateSun(180f, 225f, duration);
        RotateMoon(180f, 270f, duration);

        TweenExposure(-.8f, -.2f, duration);
    }

    #endregion

    #region Dawn -> Day

    public void DawnToDay(float duration = 5f)
    {
        TweenSkyExposure(.7f, 1.3f, duration);

        TweenLightIntensity(.55f, 1.2f, duration);

        TweenUtils.TweenSkyboxColor(gameObject, new Color(0f, .61f, 1f), duration);

        TweenLightColor(
            new Color(1f, .55f, .35f),
            Color.white,
            duration);

        TweenAmbient(
            RenderSettings.ambientLight,
            Color.white,
            duration);

        TweenFog(
            RenderSettings.fogColor,
            new Color(.72f, .84f, 1f),
            duration);

        RotateSun(225f, 320, duration);
        RotateMoon(270f, 360f, duration);


        TweenExposure(-.2f, 0f, duration);
    }

    #endregion

    //========================================================
    private void RotateSun(float from, float to, float duration)
    {
        LeanTween.value(gameObject, from, to, duration)
            .setEaseInOutSine()
            .setOnUpdate((float z) =>
            {
                sPivot.localEulerAngles =
                    new Vector3(0, 0, z);
            });
    }

    private void RotateMoon(float from, float to, float duration)
    {
        LeanTween.value(gameObject, from, to, duration)
            .setEaseInOutSine()
            .setOnUpdate((float z) =>
            {
                mPivot.localEulerAngles =
                    new Vector3(0, 0, z);
            });
    }

    private void TweenSkyExposure(float from, float to, float duration)
    {
        LeanTween.value(gameObject, from, to, duration)
            .setOnUpdate((float v) =>
            {
                skyboxMaterial.SetFloat(exposureProperty, v);
            });
    }

    private void TweenLightIntensity(float from, float to, float duration)
    {
        LeanTween.value(gameObject, from, to, duration)
            .setOnUpdate((float v) =>
            {
                sunLight.intensity = v;
            });
    }

    private void TweenLightColor(Color from, Color to, float duration)
    {
        LeanTween.value(gameObject, 0f, 1f, duration)
            .setOnUpdate((float t) =>
            {
                sunLight.color = Color.Lerp(from, to, t);
            });
    }

    private void TweenAmbient(Color from, Color to, float duration)
    {
        LeanTween.value(gameObject, 0f, 1f, duration)
            .setOnUpdate((float t) =>
            {
                RenderSettings.ambientLight =
                    Color.Lerp(from, to, t);
            });
    }

    private void TweenFog(Color from, Color to, float duration)
    {
        LeanTween.value(gameObject, 0f, 1f, duration)
            .setOnUpdate((float t) =>
            {
                RenderSettings.fogColor =
                    Color.Lerp(from, to, t);
            });
    }

    private void TweenExposure(float from, float to, float duration)
    {
        if (colorAdjustments == null)
            return;

        LeanTween.value(gameObject, from, to, duration)
            .setOnUpdate((float v) =>
            {
                colorAdjustments.postExposure.value = v;
            });
    }

    //========================================================
    [SerializeField] private Transform centerPivot;
    [SerializeField] private GameObject[] clouds;
    private Dictionary<Transform, Vector3> originalPositions = new();

    [Header("Pulse")]
    [SerializeField] private float inflateDistance = 100f;
    [SerializeField] private float duration = 0.15f;

    [ContextMenu("Pulse")]
    public void Pulse()
    {
        foreach (GameObject cloud in clouds)
        {
            Transform t = cloud.transform;

            Vector3 start = originalPositions[t];

            Vector3 dir = (start - centerPivot.position).normalized;

            Vector3 target = start + dir * inflateDistance;

            TweenUtils.Inflate(t, target, duration, start);
        }
    }

    [ContextMenu("Flash")]
    public void Flash()
    {
        TweenUtils.FlashSkybox(gameObject, new Color(1, 0, 0), .15f);
    }

    public void BoostFlash()
    {
        TweenUtils.FlashSkybox(gameObject, new Color(1, .97f, 0), .15f);
    }

    // public void Shake(float amplitude = 2f, float frequency = 2f, float duration = 0.5f)
    // {
    //     if (noise == null)
    //         return;

    //     noise.AmplitudeGain = amplitude;
    //     noise.FrequencyGain = frequency;

    //     LeanTween.value(gameObject, amplitude, 0f, duration)
    //         .setOnUpdate((float value) =>
    //         {
    //             noise.AmplitudeGain = value;
    //         });
    // }

    [ContextMenu("CamShake")]
    public void CamShake()
    {
        StartCoroutine(HitStopRoutine());
        source.GenerateImpulse(1f);
    }

    public void GentleCamShake()
    {
        source.GenerateImpulse(.3f);
    }

    private IEnumerator HitStopRoutine(float duration = .12f)
    {
        float original = Time.timeScale;

        Time.timeScale = 0;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = original;
    }

    public LTDescr Fill(
        Image image,
        float targetFill,
        float duration = 0.5f,
        LeanTweenType ease = LeanTweenType.easeOutQuad)
    {
        return LeanTween.value(
            image.gameObject,
            image.fillAmount,
            targetFill,
            duration)
            .setEase(ease)
            .setOnUpdate((float value) =>
            {
                image.fillAmount = value;
            });
    }
    public void MoveImage(RectTransform image, Vector2 targetAnchoredPos, float duration = 0.5f)
    {
        LeanTween.value(
            image.gameObject,
            image.anchoredPosition,
            targetAnchoredPos,
           duration)
            .setOnUpdate((Vector2 pos) =>
            {
                image.anchoredPosition = pos;
            })
            .setEaseOutBack();
    }

}