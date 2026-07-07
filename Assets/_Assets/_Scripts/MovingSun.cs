using UnityEngine;

public class MovingSun : MonoBehaviour
{
    [SerializeField] private float speed = 10f;

    private void Update()
    {
        if (transform.position.y >= 35)
        {
            transform.position -= Vector3.up * speed * Time.deltaTime;
        }
    }

    public void SetSpeed(float spd)
    {
        speed = spd;
    }
}
