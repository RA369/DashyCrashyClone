using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TrafficManager : MonoBehaviour
{
    [Header("Pool")]
    [SerializeField] private GameObject[] trafficPrefabs;
    [SerializeField] private Transform[] lanes;

    [SerializeField] private int poolSize = 20;

    [Header("Spawn")]
    [SerializeField] private float spawnDistance = 120f;
    [SerializeField] private float recycleDistance = -20f;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private Transform trafficCars;
    [SerializeField, Range(1, 4)]
    private int carsPerSpawn = 2;

    [Header("Speed")]
    [SerializeField] private Vector2 speedRange = new(8f, 15f);

    [Header("Lane Change")]
    [SerializeField] private Transform player;
    [SerializeField] private SpawnerLoop _sLoop;
    [SerializeField] private float laneChangeTriggerDistance = 20f;
    [SerializeField] private float laneChangeChance = 0.35f;


    private float currentTrafficSpeed;

    private readonly List<TrafficCar> cars = new();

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
                break;

            case CarState.Steady:
                break;

            case CarState.GameOver:
                currentTrafficSpeed = _sLoop.Basespeed;
                break;
        }
    }

    public void ResetAllTraffic()
    {
        //Debug.Log("Resetting All Traffic");
        if (currentCarState == CarState.InMenu) return;

        //CancelInvoke(nameof(SpawnCar));

        StopCoroutine(SpawnRoutine());

        foreach (TrafficCar car in cars)
        {
            if (car.gameObject.activeSelf)
            {
                car.ResetCar();
            }
        }
    }

    public void RestartTraffic()
    {
        //Debug.Log("Restarting Traffic");
        if (currentCarState == CarState.InMenu) return;

        //InvokeRepeating(nameof(SpawnCar), 0f, Random.Range(0.0f, spawnInterval));

        StartCoroutine(SpawnRoutine());
    }

    bool spawner = true;

    private IEnumerator SpawnRoutine()
    {
        while (spawner)
        {
            SpawnCar();
            yield return new WaitForSeconds(Random.Range(0.5f, spawnInterval));
        }
    }

    private void Start()
    {
        currentTrafficSpeed = _sLoop.Basespeed; ;

        //Pool init
        for (int i = 0; i < poolSize; i++)
        {
            GameObject prefab = trafficPrefabs[Random.Range(0, trafficPrefabs.Length)];

            GameObject go = Instantiate(prefab, trafficCars);

            TrafficCar car = go.GetComponent<TrafficCar>();

            int lane = Random.Range(0, lanes.Length);

            car.Initialize(
                lanes,
                lane,
                Random.Range(speedRange.x, speedRange.y));

            go.SetActive(false);

            car.SetTrafficManager(this);

            cars.Add(car);
        }

        InvokeRepeating(nameof(SpawnCar), 0f, Random.Range(0.0f, spawnInterval));
    }

    private bool IsSpawnLaneFree(int laneIndex)
    {
        foreach (TrafficCar car in cars)
        {
            if (!car.gameObject.activeSelf)
                continue;

            if (car.CurrentLane != laneIndex)
                continue;

            float distance = Mathf.Abs(car.transform.position.z - spawnDistance);

            if (distance < Random.Range(20.0f, spawnDistance))
                return false;
        }

        return true;
    }

    private void SpawnCar()
    {
        // Collect free lanes
        List<int> freeLanes = new();

        for (int i = 0; i < lanes.Length; i++)
        {
            if (IsSpawnLaneFree(i))
                freeLanes.Add(i);
        }

        if (freeLanes.Count == 0)
            return;

        int spawnCount = Mathf.Min(Random.Range(1, carsPerSpawn + 1), freeLanes.Count);

        for (int i = 0; i < spawnCount; i++)
        {
            // Find an inactive pooled car
            TrafficCar car = null;

            foreach (TrafficCar c in cars)
            {
                if (!c.gameObject.activeSelf)
                {
                    car = c;
                    break;
                }
            }

            if (car == null)
                return;

            // Pick a random free lane
            int laneIndex = Random.Range(0, freeLanes.Count);
            int lane = freeLanes[laneIndex];

            // Remove so another car can't use it
            freeLanes.RemoveAt(laneIndex);

            car.Initialize(
                lanes,
                lane,
                Random.Range(speedRange.x, speedRange.y));

            car.Spawn(spawnDistance);
        }
    }

    public void AddSpeedBoost()
    {
        currentTrafficSpeed = Mathf.Clamp(
            currentTrafficSpeed + _sLoop.SwipeBoost,
            _sLoop.Basespeed,
            _sLoop.MaxSpeed);
    }

    public void ReduceSpeed(float amount)
    {
        currentTrafficSpeed = Mathf.Max(
            _sLoop.Basespeed,
            currentTrafficSpeed - amount);
    }

    private void Update()
    {
        currentTrafficSpeed = Mathf.MoveTowards(
            currentTrafficSpeed,
            _sLoop.Basespeed,
            _sLoop.DecayRate * Time.deltaTime);

        foreach (TrafficCar car in cars)
        {
            if (!car.gameObject.activeSelf)
                continue;

            car.SetSpeed(currentTrafficSpeed);

            // Recycle
            if (car.transform.position.z < recycleDistance)
            {
                car.gameObject.SetActive(false);
                continue;
            }

            // Player is approaching from behind
            float distance = car.transform.position.z - player.position.z;

            if (distance > 5f &&
                distance < laneChangeTriggerDistance &&
                !car.IsChangingLane &&
                Random.value < laneChangeChance * Time.deltaTime)
            {
                int offset = Random.Range(1, 3);   // 1 or 2

                if (Random.value < 0.5f)
                    offset *= -1;

                car.TryLaneChange(offset);
            }
        }
    }
}