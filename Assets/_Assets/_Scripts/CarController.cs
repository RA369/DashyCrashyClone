using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public enum Car
{
	[InspectorName("Sedan")]
	Sedan,
	[InspectorName("Hatchback")]
	Hatchback
}

public enum CarState
{
	[InspectorName("InMenu")]
	InMenu,
	[InspectorName("Steady")]
	Steady,
	[InspectorName("GameOver")]
	GameOver
}

public class CarController : MonoBehaviour
{
	[Header("Audio")]
	public AudioClip boost;
	public AudioClip jump;
	public AudioClip punch;
	public AudioClip turn;
	public AudioClip accept;
	public AudioSource _Asource;

	[Header("Dependency")]
	[SerializeField] private SpawnerLoop _sLoop;
	[SerializeField] private TrafficManager _tLoop;
	[SerializeField] private ScoreManager _score;
	[SerializeField] private Transform _followCamTarget;
	[SerializeField] private DayNightTransition _sky;

	[Header("Settings")]
	[SerializeField] private Vector2 minMaxXPos = new Vector2(5f, -5f);
	[SerializeField] private float horizontalStepCount = 5f;
	[SerializeField] private float swipeThreshold = 50f;
	[SerializeField] private float tapThreshold = 10f;
	[SerializeField] private AudioSource Horn;
	[SerializeField] private GameObject Sedan;
	[SerializeField] private GameObject Hatchback;
	[SerializeField] private Car selectedCar = Car.Sedan;
	[SerializeField] private CarState currentCarState = CarState.InMenu;
	[SerializeField] private EventSO crashEvent;
	[SerializeField] private float maxTilt = 15f;
	[SerializeField] private int SwipeCountForCamChange = 4;
	[SerializeField] private float boostHoldTime = 2f;

	private GameObject currentCar;
	private Rigidbody rb;
	[SerializeField] private float crashForce = 800f;
	[SerializeField] private float liftForce = 800f;
	[SerializeField] private float flipTorque = 600f;

	private float speed = 50f;
	private bool isMoving = false;
	private int currentStep = 0;
	private Vector3 targetPosition;
	private Vector2 swipeStartPosMouse;
	private bool isSwipingMouse = false;
	private Vector2 swipeStartPosTouch;
	private bool isSwipingTouch = false;
	private Coroutine boostRoutine;
	private bool boosted;
	private int SwipeCounter = 0;


	[Header("Events")]
	public UnityEvent TurnLeft;
	public UnityEvent TurnRight;
	public UnityEvent Jump;
	public UnityEvent Land;
	public UnityEvent Boost;
	public UnityEvent Boost2;
	public UnityEvent Boost3;
	public UnityEvent Boost4;
	public UnityEvent Steady;
	public UnityEvent GameStart;

	[SerializeField] private EventSO LeftSideEvent;
	[SerializeField] private EventSO RightEventEvent;
	[SerializeField] private EventSO IndicatorOfEvent;

	public void EnterSteady() => SetState(CarState.Steady);
	private float stepSize = 1;
	private void SetState(CarState newState)
	{
		if (currentCarState != newState)
		{
			currentCarState = newState;
			_sLoop.CurrentCarState = newState;
			_tLoop.CurrentCarState = newState;
			_score.CurrentCarState = newState;

			Debug.Log("Car State changed to: " + currentCarState.ToString());
		}
	}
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

				break;
		}
	}


	void OnEnable()
	{
		crashEvent.OnEventRaised += Crashed;
	}

	void OnDisable()
	{
		crashEvent.OnEventRaised -= Crashed;
	}

	void Crashed()
	{
		_Asource.PlayOneShot(punch);
		if (rotationTweenId != -1)
		{
			LeanTween.cancel(rotationTweenId);
			rotationTweenId = -1;
		}
		if (boostRoutine != null)
		{
			boosted = false;
			StopCoroutine(boostRoutine);
			boostRoutine = null;
		}
		SwipeCounter = 0;
		Steady?.Invoke();
		_sky.KO();
		rb = currentCar.GetComponent<Rigidbody>();
		SetState(CarState.GameOver);
		//Debug.Log("GameOver [CC]");
		rb.isKinematic = false;
		ApplyCrash(UnityEngine.Random.value < 0.5f ? Vector3.right * crashForce : Vector3.left * crashForce, Vector3.up * liftForce, _sLoop.CurrentSpeed > 100 ? Vector3.forward * _sLoop.CurrentSpeed / 10 : Vector3.forward * _sLoop.CurrentSpeed / 7, Vector3.right * flipTorque);
		rb.useGravity = true;
		LeanTween.cancel(currentCar);
		LeanTween.cancel(gameObject);
	}

	private void Start()
	{
		stepSize = (minMaxXPos.y - minMaxXPos.x) / horizontalStepCount;
		currentStep = Mathf.RoundToInt((transform.position.x - minMaxXPos.x) / stepSize);
		currentStep = Mathf.Clamp(currentStep, 0, (int)horizontalStepCount);
		targetPosition = transform.position;

		SwitchCar(selectedCar);

		Debug.Log("Game Started with Car: " + selectedCar.ToString());
	}

	private void SwitchCar(Car selectedCar)
	{
		if (currentCar != null)
		{
			currentCar.SetActive(false);
		}

		switch (selectedCar)
		{
			case Car.Sedan:
				currentCar = Sedan;
				break;
			case Car.Hatchback:
				currentCar = Hatchback;
				break;
			default:
				throw new ArgumentOutOfRangeException();
		}

		currentCar.SetActive(true);
	}

	private void Update()
	{
		/* if (Keyboard.current != null)
		{
			if (Keyboard.current.leftArrowKey.wasPressedThisFrame) {
				MoveHorizontal(1);
			} else if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
			{
				MoveHorizontal(-1);
			}
		} */

		if (currentCarState.Equals(CarState.GameOver))
		{
			return;
		}

		HandleMouseSwipe();
		HandleTouchSwipe();

		if (isMoving)
		{
			transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
		}
		else
		{
			transform.position = new Vector3(targetPosition.x, transform.position.y, transform.position.z);
		}
	}

	private void HandleMouseSwipe()
	{
		if (Mouse.current == null)
		{
			return;
		}

		if (Mouse.current.leftButton.wasPressedThisFrame)
		{
			isSwipingMouse = true;
			swipeStartPosMouse = Mouse.current.position.ReadValue();
		}
		else if (Mouse.current.leftButton.isPressed && isSwipingMouse)
		{
		}
		else if (Mouse.current.leftButton.wasReleasedThisFrame && isSwipingMouse)
		{
			Vector2 endPos = Mouse.current.position.ReadValue();
			Vector2 delta = endPos - swipeStartPosMouse;
			isSwipingMouse = false;

			if (Mathf.Abs(delta.x) > swipeThreshold && Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
			{
				if (delta.x < 0f)
				{
					//Send Tilt Signal
					MoveHorizontal(1);
					TurnRight?.Invoke();
				}
				else
				{
					//Send Tilt Signal
					MoveHorizontal(-1);
					TurnLeft?.Invoke();
				}
			}

			if (Mathf.Abs(delta.y) > swipeThreshold && Mathf.Abs(delta.y) > Mathf.Abs(delta.x))
			{
				if (delta.y > 0f)
				{
					OnSwipeUp();
				}
				else
				{
					OnSwipeDown(); // optional
				}
			}

			if (delta.magnitude < tapThreshold)
			{
				OnTap();
			}
		}
	}

	private void HandleTouchSwipe()
	{
		if (Touchscreen.current == null)
		{
			return;
		}

		var primary = Touchscreen.current.primaryTouch;
		if (!primary.press.isPressed && !isSwipingTouch)
		{
			return;
		}

		if (primary.press.wasPressedThisFrame)
		{
			isSwipingTouch = true;
			swipeStartPosTouch = primary.position.ReadValue();
		}
		else if (primary.press.isPressed && isSwipingTouch)
		{
		}
		else if (primary.press.wasReleasedThisFrame && isSwipingTouch)
		{
			Vector2 endPos = primary.position.ReadValue();
			Vector2 delta = endPos - swipeStartPosTouch;
			isSwipingTouch = false;

			if (Mathf.Abs(delta.x) > swipeThreshold && Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
			{
				if (delta.x < 0f)
				{
					//Send Tilt Signal
					MoveHorizontal(1);
					TurnRight?.Invoke();
				}
				else
				{
					//Send Tilt Signal
					MoveHorizontal(-1);
					TurnLeft?.Invoke();
				}
			}

			if (Mathf.Abs(delta.y) > swipeThreshold && Mathf.Abs(delta.y) > Mathf.Abs(delta.x))
			{
				if (delta.y > 0f)
				{
					OnSwipeUp();
				}
				else
				{
					OnSwipeDown();
				}
			}

			if (delta.magnitude < tapThreshold)
			{
				OnTap();
			}
		}
	}

	private void MoveHorizontal(int direction)
	{
		bool canMoveLeft = currentStep > 0;
		bool canMoveRight = currentStep < horizontalStepCount;

		// Check if movement is allowed
		if ((direction < 0 && !canMoveLeft) || (direction > 0 && !canMoveRight))
		{
			return;
		}
		//float stepSize = (minMaxXPos.y - minMaxXPos.x) / horizontalStepCount;
		currentStep += direction;
		currentStep = Mathf.Clamp(currentStep, 0, (int)horizontalStepCount);
		float newXPos = minMaxXPos.x + currentStep * stepSize;
		targetPosition = new Vector3(newXPos, transform.position.y, transform.position.z);
		isMoving = Vector3.Distance(transform.position, targetPosition) > 0.1f;
		RotateCar(-direction);
		_Asource.PlayOneShot(turn);
		if (direction < 0)
		{
			RightEventEvent?.RaiseEvent();
		}
		else
		{
			LeftSideEvent?.RaiseEvent();
		}
	}
	private int rotationTweenId = -1;
	private void RotateCar(int direction)
	{
		LeanTween.cancel(currentCar);

		// Cancel any pending reset
		if (rotationTweenId != -1)
		{
			LeanTween.cancel(rotationTweenId);
			rotationTweenId = -1;
		}

		LeanTween.rotateY(
			currentCar,
			maxTilt * direction,
			0.05f)
			.setEaseOutQuad()
			.setOnComplete(() =>
			{
				rotationTweenId = LeanTween.delayedCall(
					currentCar,
					0.1f,
					ResetRotation).id;
			});
	}

	private void ResetRotation()
	{
		rotationTweenId = -1;

		LeanTween.cancel(currentCar);

		LeanTween.rotateY(
			currentCar,
			0f,
			0.18f)
			.setEaseOutBack();

		IndicatorOfEvent?.RaiseEvent();
	}

	private void MoveVertical()
	{
		StartCoroutine(MoveVerticalRoutine());
	}

	IEnumerator MoveVerticalRoutine()
	{
		float wait = Mathf.Max(.1f, (_sLoop.Basespeed / 10) - 4);
		yield return new WaitForSeconds(wait);
		Land?.Invoke();
	}

	private void BoostStarted()
	{
		StartCoroutine(BoostRoutine());
	}

	private IEnumerator BoostRoutine()
	{
		yield return new WaitForSeconds(boostHoldTime);

		boosted = false;

		boostRoutine = null;

		Steady?.Invoke();

		SwipeCounter = 0;

		//BoostEnded();
	}

	private void OnSwipeUp()
	{
		switch (currentCarState)
		{
			case CarState.InMenu:
				GameStart?.Invoke();
				break;

			case CarState.Steady:

				_sLoop.AddSpeedBoost();
				_tLoop.AddSpeedBoost();

				// Enter boost once
				if (!boosted)
				{
					boosted = true;
					Boost?.Invoke();
					_Asource.PlayOneShot(boost);
				}

				// Refresh boost timer
				if (boostRoutine != null)
				{
					Debug.Log("Reseting boost swipe time");
					StopCoroutine(boostRoutine);
				}

				boostRoutine = StartCoroutine(BoostRoutine());

				SwipeCounter++;

				if (SwipeCounter == SwipeCountForCamChange)
				{
					Boost2?.Invoke();
					_Asource.PlayOneShot(boost);

				}
				else if (SwipeCounter == SwipeCountForCamChange * 2)
				{
					Boost3?.Invoke();
					_Asource.PlayOneShot(boost);
				}
				else if (SwipeCounter == SwipeCountForCamChange * 3)
				{
					Boost4?.Invoke();
					_Asource.PlayOneShot(boost);
				}

				break;

			case CarState.GameOver:
				break;
		}
	}

	private void OnSwipeDown()
	{
		Debug.Log("Swipe Down");
		_sLoop.ReduceSpeed(5f);
		_tLoop.ReduceSpeed(5f);
		Steady?.Invoke();
	}

	private void OnTap()
	{
		Debug.Log("Tap detected");
		Horn.Play();
	}

	public void ResetCar()
	{
		StopAllCoroutines();

		rb = currentCar.GetComponent<Rigidbody>();

		if (!rb.isKinematic)
		{
			rb.linearVelocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;
		}

		// Disable physics first
		rb.isKinematic = true;
		rb.useGravity = false;

		// Reset controller
		transform.position = Vector3.zero;
		transform.rotation = Quaternion.identity;

		// Reset visual
		currentCar.transform.localPosition = Vector3.zero;
		currentCar.transform.localRotation = Quaternion.identity;

		// Reset movement state
		isMoving = false;
		currentStep = 2; // centre lane
		targetPosition = transform.position;

		IndicatorOfEvent?.RaiseEvent();

		TweenUtils.TweenSkyboxColor(gameObject, new Color(0, .61f, 1f), .1f);
	}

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

}
