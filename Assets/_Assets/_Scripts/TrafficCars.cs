using System.Collections;
using UnityEngine;

public class TrafficCar : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float laneChangeSpeed = 6f;

    [Header("Lane Change")]
    [SerializeField] private GameObject leftIndicator;
    [SerializeField] private GameObject rightIndicator;
    [SerializeField] private GameObject leftIndicator_RB;
    [SerializeField] private GameObject rightIndicator_RB;

    [SerializeField] private LayerMask trafficLayer;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float laneCheckDistance = 6f;

    [Header("Crash")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float crashForce = 800f;
    [SerializeField] private float liftForce = 800f;
    [SerializeField] private float flipTorque = 600f;
    [SerializeField] private float groundSpeed = 600f;
    [SerializeField] private float recycleDelay = 2.5f;

    [SerializeField] private EventSO crashEvent;

    private bool crashed;
    public bool Crashed => crashed;

    private Transform[] lanes;

    private int currentLane;
    public int CurrentLane => currentLane;

    private bool changingLane;
    public bool IsChangingLane => changingLane;

    TrafficManager trafficManager;
    public void SetTrafficManager(TrafficManager manager)
    {
        trafficManager = manager;
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public void Initialize(Transform[] laneTransforms, int laneIndex, float moveSpeed)
    {
        lanes = laneTransforms;
        currentLane = laneIndex;
        speed = moveSpeed;
    }

    private void Update()
    {
        if (crashed) return;

        if (trafficManager.CurrentCarState == CarState.GameOver)
        {
            MoveAForward();
        }
        else
        {
            MoveForward();
        }
    }

    private void FixedUpdate()
    {
        if (crashed)
        {
            rb.AddForce(Vector3.down * 9.8f, ForceMode.Acceleration);
            return;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("Player"))
            return;

        crashed = true;

        StopAllCoroutines();

        ContactPoint contact = collision.GetContact(0);

        Vector3 localHit = transform.InverseTransformDirection(-contact.normal);

        if (Mathf.Abs(localHit.x) > Mathf.Abs(localHit.z))
        {
            if (localHit.x > 0)
            {
                //Debug.Log("Hit on RIGHT side");
                HitFromRight();
            }
            else
            {
                //Debug.Log("Hit on LEFT side");
                HitFromLeft();
            }
        }
        else
        {
            if (localHit.z > 0)
            {
                //Debug.Log("Hit from FRONT");
                HitFromFront();
            }
            else
            {
                //Debug.Log("Hit from BACK");
                HitFromBack();
            }
        }

        StartCoroutine(ReturnToPool());
    }

    #region CRASH
    private void ApplyCrash(
    Vector3 sideForce,
    Vector3 upForce,
    Vector3 forwardForce,
    Vector3 torque)
    {
        rb.AddForce(sideForce, ForceMode.Impulse);
        rb.AddForce(upForce, ForceMode.Impulse);
        rb.AddForce(forwardForce, ForceMode.Impulse);
        rb.AddTorque(torque, ForceMode.Impulse);
    }
    private void HitFromLeft()
    {
        switch (trafficManager.CurrentCarState)
        {
            case CarState.InMenu:
                ApplyCrash(Vector3.right * crashForce, Vector3.up * liftForce, Vector3.back * groundSpeed, Vector3.back * flipTorque);
                break;

            case CarState.Steady:
                ApplyCrash(Vector3.right * crashForce / 2, Vector3.up * liftForce / 2, Vector3.back * groundSpeed / 2, Vector3.back * flipTorque / 2);
                crashEvent.RaiseEvent();
                break;

            case CarState.GameOver:
                break;
        }
    }

    private void HitFromRight()
    {
        switch (trafficManager.CurrentCarState)
        {
            case CarState.InMenu:
                ApplyCrash(Vector3.left * crashForce, Vector3.up * liftForce, Vector3.back * groundSpeed, Vector3.back * flipTorque);
                break;

            case CarState.Steady:
                ApplyCrash(Vector3.left * crashForce / 2, Vector3.up * liftForce / 2, Vector3.back * groundSpeed / 2, Vector3.back * flipTorque / 2);
                crashEvent.RaiseEvent();
                break;

            case CarState.GameOver:
                break;
        }
    }

    private void HitFromFront()
    {
        rb.AddForce(Vector3.back * groundSpeed, ForceMode.Impulse);
    }

    private void HitFromBack()
    {
        switch (trafficManager.CurrentCarState)
        {
            case CarState.InMenu:
                ApplyCrash(Random.value < 0.5f ? Vector3.right * crashForce : Vector3.left * crashForce, Vector3.up * liftForce, Vector3.back * groundSpeed, Vector3.back * flipTorque);
                break;

            case CarState.Steady:
                ApplyCrash(Random.value < 0.5f ? Vector3.right * crashForce / 2 : Vector3.left * crashForce / 2, Vector3.up * liftForce / 2, Vector3.back * groundSpeed / 2, Vector3.back * flipTorque / 2);
                crashEvent.RaiseEvent();
                break;

            case CarState.GameOver:
                break;
        }
    }
    #endregion

    private IEnumerator ReturnToPool()
    {
        yield return new WaitForSeconds(recycleDelay);

        ResetCar();
    }

    public void ResetCar()
    {
        StopAllCoroutines();

        LeanTween.cancel(gameObject);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.rotation = Quaternion.identity;

        leftIndicator.SetActive(false);
        rightIndicator.SetActive(false);
        leftIndicator_RB.SetActive(false);
        rightIndicator_RB.SetActive(false);

        changingLane = false;
        crashed = false;

        gameObject.SetActive(false);
    }

    private void MoveForward()
    {
        transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);
    }

    public void MoveAForward()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.World);
    }

    private void OnDrawGizmosSelected()
    {
        if (lanes == null || currentLane >= lanes.Length)
            return;

        Gizmos.color = Color.yellow;

        Vector3 pos = new Vector3(
            lanes[currentLane].position.x,
            transform.position.y,
            transform.position.z);

        Gizmos.DrawWireCube(
            pos,
            new Vector3(2f, 2f, laneCheckDistance * 2));
    }

    private bool IsLaneFree(int targetLane)
    {
        Vector3 checkPosition = new Vector3(
            lanes[targetLane].position.x,
            transform.position.y,
            transform.position.z);

        Collider[] hits = Physics.OverlapBox(
            checkPosition,
            new Vector3(1f, 1f, laneCheckDistance),
            Quaternion.identity,
            trafficLayer | playerLayer);

        foreach (Collider hit in hits)
        {
            if (hit.gameObject == gameObject)
                continue;

            if (hit.GetComponent<TrafficCar>() != null)
                return false;
        }

        return true;
    }

    public bool TryLaneChange(int laneOffset)
    {
        if (changingLane)
            return false;

        int targetLane = currentLane + laneOffset;

        if (targetLane < 0 || targetLane >= lanes.Length)
            return false;

        int step = laneOffset > 0 ? 1 : -1;

        // Check every lane crossed
        for (int lane = currentLane + step;
             lane != targetLane + step;
             lane += step)
        {
            if (!IsLaneFree(lane))
                return false;
        }

        StartCoroutine(ChangeLaneRoutine(targetLane));
        return true;
    }

    private void RotateCar(int direction)
    {
        LeanTween.cancel(gameObject);

        LeanTween.rotateY(
            gameObject,
            21 * direction,
            0.15f)
            .setEaseOutQuad();
    }

    private void ResetRotation()
    {
        LeanTween.cancel(gameObject);

        LeanTween.rotateY(
            gameObject,
            0,
            0.18f)
            .setEaseOutBack();
    }

    private IEnumerator ChangeLaneRoutine(int targetLane)
    {
        changingLane = true;

        float deltaX = lanes[targetLane].position.x - lanes[currentLane].position.x;

        bool movingLeft = deltaX < 0f;

        if (movingLeft)
        {
            leftIndicator.SetActive(true);
            leftIndicator_RB.SetActive(true);
            RotateCar(-1);
        }
        else
        {
            rightIndicator.SetActive(true);
            rightIndicator_RB.SetActive(true);
            RotateCar(1);
        }

        Vector3 target =
            new Vector3(
                lanes[targetLane].position.x,
                transform.position.y,
                transform.position.z);

        while (Mathf.Abs(transform.position.x - target.x) > 0.02f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                laneChangeSpeed * Time.deltaTime);

            yield return null;
        }

        transform.position = target;
        ResetRotation();

        leftIndicator.SetActive(false);
        rightIndicator.SetActive(false);
        leftIndicator_RB.SetActive(false);
        rightIndicator_RB.SetActive(false);

        currentLane = targetLane;
        changingLane = false;
    }

    public void Spawn(float spawnZ)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.rotation = Quaternion.identity;

        transform.position = new Vector3(
            lanes[currentLane].position.x,
            lanes[currentLane].position.y,
            spawnZ + Random.Range(30, 100));

        crashed = false;

        gameObject.SetActive(true);
    }
}