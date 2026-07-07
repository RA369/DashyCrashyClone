using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackUtils : MonoBehaviour
{
    public static FeedbackUtils Instance;

    [Header("References")]
    [SerializeField] private CameraEffects cameraFX;
    [SerializeField] private PostProcessingUtils postFX;

    [Header("UI")]
    [SerializeField] private Image screenFlash;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private TMP_Text rewardText;

    [Header("Audio")]
    [SerializeField] private AudioClip successClip;
    [SerializeField] private AudioClip failClip;
    [SerializeField] private AudioClip comboClip;
    [SerializeField] private AudioClip rewardClip;

    private void Awake()
    {
        Instance = this;
    }

    //========================================================
    // COMBO
    //========================================================

    public void ComboPopup(string combo)
    {
        comboText.text = combo;

        comboText.gameObject.SetActive(true);

        UITweenUtils.ScorePop(comboText);

        ColorTweenUtils.FlashWhite(comboText);

        AudioUtils.Instance.Play(comboClip);
    }

    //========================================================
    // REWARD
    //========================================================

    public void RewardPopup(string reward)
    {
        rewardText.text = reward;

        rewardText.gameObject.SetActive(true);

        UITweenUtils.Bounce(rewardText.rectTransform);

        ColorTweenUtils.Tween(
            rewardText,
            Color.yellow);

        AudioUtils.Instance.Play(rewardClip);

        postFX.BloomPulse(2);
    }

    //========================================================
    // SCREEN FLASH
    //========================================================

    public void ScreenFlash(
        Color color,
        float duration = .15f)
    {
        screenFlash.color =
            new Color(
                color.r,
                color.g,
                color.b,
                0);

        LeanTween.value(
            screenFlash.gameObject,
            0,
            .8f,
            duration * .5f)
            .setOnUpdate(a =>
            {
                Color c = screenFlash.color;
                c.a = a;
                screenFlash.color = c;
            })
            .setOnComplete(() =>
            {
                LeanTween.value(
                    screenFlash.gameObject,
                    .8f,
                    0,
                    duration * .5f)
                    .setOnUpdate(a =>
                    {
                        Color c = screenFlash.color;
                        c.a = a;
                        screenFlash.color = c;
                    });
            });
    }

    //========================================================
    // OBJECT FLASH
    //========================================================

    public void ObjectFlash(SpriteRenderer sprite)
    {
        ColorTweenUtils.Flash(sprite,
            Color.white,
            .08f);
    }

    //========================================================
    // HIT
    //========================================================

    public void HitConfirmation()
    {
        cameraFX.Shake(.15f, .12f);

        postFX.ChromaticPulse(.3f);
    }

    //========================================================
    // SUCCESS
    //========================================================

    public void Success()
    {
        cameraFX.FOVPunch();

        postFX.BloomPulse(2);

        AudioUtils.Instance.Play(successClip);
    }

    //========================================================
    // FAILURE
    //========================================================

    public void Failure()
    {
        cameraFX.Shake(.35f, .2f);

        postFX.VignetteFlash(.45f);

        postFX.ChromaticPulse(.6f);

        AudioUtils.Instance.Play(failClip);
    }
}