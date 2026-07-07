using UnityEngine;

public class MovingCloud : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    

    private void Update()
    {
        if(transform.position.x >= 400)
        {
            transform.position = new Vector3(-450,transform.position.y,transform.position.z);
        }
        transform.position -= Vector3.left * speed * Time.deltaTime;
    }

    public void SetSpeed(float spd)
    {
        speed = spd;
    }
}
