using System.Collections.Generic;
using UnityEngine;

public class SpawnerLoop : MonoBehaviour
{
	[Header("Road Segments (Back → Front)")]
	[SerializeField] private Transform[] segments;

	[Header("Loop Settings")]
	[SerializeField] private float recycleZ = -20f;
	[SerializeField] private float segmentLength = 20f;

	[Header("Speed")]
	[SerializeField] private float baseSpeed = 10f;
	public float Basespeed => baseSpeed;
	[SerializeField] private float maxSpeed = 30f;
	public float MaxSpeed => maxSpeed;
	[SerializeField] private float swipeBoost = 2f;
	public float SwipeBoost => swipeBoost;
	[SerializeField] private float decayRate = 3f;
	[SerializeField] private float gameDecayRateMultiplier = 3f;
	public float DecayRate => decayRate;

	private readonly Queue<Transform> segmentQueue = new();

	private float currentSpeed;
	public float CurrentSpeed => currentSpeed;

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
				baseSpeed = 70f;
				Debug.Log(baseSpeed);
				break;

			case CarState.Steady:
				baseSpeed = 50f;
				Debug.Log(baseSpeed);
				break;

			case CarState.GameOver:
				baseSpeed = 0f;
				Debug.Log(baseSpeed);
				break;
		}
	}

	private void Awake()
	{
		foreach (Transform segment in segments)
		{
			segmentQueue.Enqueue(segment);
		}
	}

	private void Start()
	{
		currentSpeed = baseSpeed;
	}

	private void Update()
	{
		// Gradually return to base speed
		if (currentCarState == CarState.GameOver)
		{
			currentSpeed = Mathf.MoveTowards(
				currentSpeed,
				baseSpeed,
				decayRate * (currentSpeed / gameDecayRateMultiplier) * Time.deltaTime);
		}
		else
		{
			currentSpeed = Mathf.MoveTowards(
				currentSpeed,
				baseSpeed,
				decayRate * Time.deltaTime);
		}

		float move = currentSpeed * Time.deltaTime;

		// Move all road segments
		foreach (Transform segment in segmentQueue)
		{
			segment.Translate(Vector3.back * move, Space.World);
		}

		// Recycle first segment
		Transform first = segmentQueue.Peek();
		if (first.position.z <= recycleZ)
		{
			first = segmentQueue.Dequeue();

			Transform last = null;
			foreach (Transform segment in segmentQueue)
			{
				last = segment;
			}

			first.position = new Vector3(
				first.position.x,
				first.position.y,
				last.position.z + segmentLength);

			segmentQueue.Enqueue(first);
		}
	}

	/// <summary>
	/// Call this whenever the player performs a successful swipe.
	/// </summary>
	public void AddSpeedBoost()
	{
		currentSpeed = Mathf.Clamp(
			currentSpeed + swipeBoost,
			baseSpeed,
			maxSpeed);

		Debug.Log($"Speed Boost! Current Speed: {currentSpeed}");
	}

	/// <summary>
	/// Used by collisions or other gameplay to reduce speed.
	/// </summary>
	public void ReduceSpeed(float amount)
	{
		currentSpeed = Mathf.Max(baseSpeed, currentSpeed - amount);
		Debug.Log($"Speed Reduced! Current Speed: {currentSpeed}");
	}

}