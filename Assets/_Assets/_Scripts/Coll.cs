using System;
using UnityEngine;

public class Coll : MonoBehaviour
{
    [SerializeField] private EventSO CrashEvent;

    [SerializeField] private EventSO LeftSideEvent;
    [SerializeField] private EventSO RightEventEvent;
    [SerializeField] private EventSO IndicatorOfEvent;


    public GameObject leftIndicator_front;
    public GameObject leftIndicator_back;
    public GameObject rightIndicator_front;
    public GameObject rightIndicator_back;

    void OnEnable()
    {
        LeftSideEvent.OnEventRaised += LeftSideIndicator_On;
        RightEventEvent.OnEventRaised += RightSideIndicator_On;
        IndicatorOfEvent.OnEventRaised += Indicator_Off;
    }
    void OnDisable()
    {
        LeftSideEvent.OnEventRaised -= LeftSideIndicator_On;
        RightEventEvent.OnEventRaised -= RightSideIndicator_On;
        IndicatorOfEvent.OnEventRaised -= Indicator_Off;
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Road"))
        {
            CrashEvent?.RaiseEvent();
        }
    }


    private void LeftSideIndicator_On()
    {
        //Debug.Log("LEFT");
        leftIndicator_front.SetActive(true);
        leftIndicator_back.SetActive(true);
    }

    private void RightSideIndicator_On()
    {
        //Debug.Log("RIGHT");
        rightIndicator_front.SetActive(true);
        rightIndicator_back.SetActive(true);
    }

    private void Indicator_Off()
    {
        leftIndicator_front.SetActive(false);
        leftIndicator_back.SetActive(false);
        rightIndicator_front.SetActive(false);
        rightIndicator_back.SetActive(false);
    }
}
