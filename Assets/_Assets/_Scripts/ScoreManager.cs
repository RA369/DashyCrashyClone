using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text go_scoreText;
    [SerializeField] private DayNightTransition DNN;

    [SerializeField] private RectTransform progressImage;

    [Header("Progress")]
    [SerializeField] private int maxScore = 220;
    [SerializeField] private float minX = -430f;
    [SerializeField] private float maxX = 430f;

    public void UpdateProgress(int score)
    {
        score = Mathf.Clamp(score, 0, maxScore);

        float t = score / (float)maxScore;

        Vector2 pos = progressImage.anchoredPosition;
        pos.x = Mathf.Lerp(minX, maxX, t);
        progressImage.anchoredPosition = pos;
    }

    [SerializeField] private int scorePerSecond = 1;

    private int score;

    private CarState currentCarState;
    public CarState CurrentCarState
    {
        get => currentCarState;
        set
        {
            if (currentCarState == value)
                return;

            currentCarState = value;
            OnCarStateChanged(value);
        }
    }
    private void OnCarStateChanged(CarState state)
    {
        switch (state)
        {
            case CarState.InMenu:
                score = 0;
                scoreText.text = "";
                break;

            case CarState.Steady:
                CancelInvoke(nameof(AddScore));
                InvokeRepeating(nameof(AddScore), 1f, 1f);
                break;

            case CarState.GameOver:
                ResetScore();
                break;
        }
    }

    private void AddScore()
    {
        score += scorePerSecond;
        scoreText.text = score.ToString(); TweenUtils.PlayJelly(scoreText.rectTransform); UpdateProgress(score);
        go_scoreText.text = "Score " + score.ToString();

        if (score >= maxScore / 4)
        {
            DNN.DayToDusk();
        }
        else if (score >= maxScore / 2)
        {
            DNN.DuskToNight();
        }
        else if (score >= maxScore)
        {
            DNN.NightToDawn();
        }
    }

    public void AddBonus(int amount)
    {
        score += amount;
        scoreText.text = score.ToString();
        go_scoreText.text = "Score " + score.ToString();
    }

    public void ResetScore()
    {
        CancelInvoke(nameof(AddScore));

        score = 0;
        scoreText.gameObject.SetActive(false);
        scoreText.text = "0";
        //go_scoreText.text = "Score 0";
    }

    public int Score => score;


}