using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private EventSO crashEvent;

    [SerializeField] private GameObject MenuButton;
    [SerializeField] private GameObject MiniMap;
    [SerializeField] private GameObject Score;
    [SerializeField] private GameObject Title;
    [SerializeField] private GameObject GameOver;


    void OnEnable()
    {
        crashEvent.OnEventRaised += () => gameoverHUD();
    }

    public void gameoverHUD()
    {
        StartCoroutine(SetHUD());
    }
    private IEnumerator SetHUD()
    {
        yield return new WaitForSeconds(5f);
        MenuButton.SetActive(true);
        MiniMap.SetActive(false);
        Score.SetActive(false);
        //Title.SetActive(true);
        GameOver.SetActive(true);

        TweenUtils.TweenSkyboxColor(gameObject, new Color(1, .0f, 0f), 1f);
    }

    void OnDisable()
    {
        crashEvent.OnEventRaised -= () => SetHUD();
    }
}
