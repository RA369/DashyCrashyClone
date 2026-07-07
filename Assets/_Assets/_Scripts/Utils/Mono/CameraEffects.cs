using UnityEngine;

public class CameraEffects : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera cam;

    private Vector3 defaultPosition;
    private Vector3 defaultRotation;
    private float defaultFOV;

    private void Awake()
    {
        if (cam == null)
            cam = GetComponent<Camera>();

        defaultPosition = transform.localPosition;
        defaultRotation = transform.localEulerAngles;
        defaultFOV = cam.fieldOfView;
    }

    #region SHAKE

    public void Shake(float strength = 0.3f, float duration = 0.2f)
    {
        LeanTween.cancel(gameObject);

        LeanTween.moveLocal(gameObject,
                defaultPosition + Random.insideUnitSphere * strength,
                0.03f)
            .setLoopPingPong(Mathf.CeilToInt(duration / 0.06f))
            .setOnComplete(() =>
            {
                transform.localPosition = defaultPosition;
            });
    }

    #endregion

    #region BUMP / RECOIL

    public void Bump(Vector3 direction, float distance = 0.35f, float duration = 0.08f)
    {
        LeanTween.cancel(gameObject);

        LeanTween.moveLocal(gameObject,
                defaultPosition + direction.normalized * distance,
                duration)
            .setEaseOutQuad()
            .setOnComplete(() =>
            {
                LeanTween.moveLocal(gameObject, defaultPosition, duration)
                    .setEaseInQuad();
            });
    }

    #endregion

    #region ZOOM

    public void Zoom(float targetFOV, float duration = 0.25f)
    {
        LeanTween.value(gameObject, cam.fieldOfView, targetFOV, duration)
            .setEaseInOutQuad()
            .setOnUpdate(v => cam.fieldOfView = v);
    }

    public void ZoomBack(float duration = 0.25f)
    {
        Zoom(defaultFOV, duration);
    }

    #endregion

    #region FOV PUNCH

    public void FOVPunch(float amount = 8f, float duration = 0.08f)
    {
        LeanTween.value(gameObject,
                defaultFOV,
                defaultFOV + amount,
                duration)
            .setEaseOutQuad()
            .setOnUpdate(v => cam.fieldOfView = v)
            .setOnComplete(() =>
            {
                LeanTween.value(gameObject,
                        cam.fieldOfView,
                        defaultFOV,
                        duration * 2)
                    .setEaseOutBack()
                    .setOnUpdate(v => cam.fieldOfView = v);
            });
    }

    #endregion

    #region PAN

    public void Pan(Vector3 offset, float duration = 0.4f)
    {
        LeanTween.moveLocal(gameObject,
                defaultPosition + offset,
                duration)
            .setEaseInOutSine();
    }

    public void ResetPan(float duration = 0.4f)
    {
        LeanTween.moveLocal(gameObject,
                defaultPosition,
                duration)
            .setEaseInOutSine();
    }

    #endregion

    #region ROTATION SHAKE

    public void RotationShake(float angle = 4f, float duration = 0.15f)
    {
        LeanTween.rotateLocal(gameObject,
                defaultRotation + Random.insideUnitSphere * angle,
                0.03f)
            .setLoopPingPong(Mathf.CeilToInt(duration / 0.06f))
            .setOnComplete(() =>
            {
                transform.localEulerAngles = defaultRotation;
            });
    }

    #endregion

    #region OFFSET

    public void Offset(Vector3 offset, float duration = 0.25f)
    {
        LeanTween.moveLocal(gameObject,
                defaultPosition + offset,
                duration)
            .setEaseOutQuad();
    }

    public void ResetOffset(float duration = 0.25f)
    {
        LeanTween.moveLocal(gameObject,
                defaultPosition,
                duration)
            .setEaseOutQuad();
    }

    #endregion

    #region IMPULSE

    public void Impulse(Vector3 direction, float force = 0.5f)
    {
        Bump(direction, force, 0.05f);
        RotationShake(force * 8f, 0.12f);
    }

    #endregion
}