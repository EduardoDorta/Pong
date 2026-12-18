using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    [SerializeField]
    float speed = 2.0f;
    [SerializeField]
    float incrementSpeed = 0.3f;
    [SerializeField]
    float maxBallSpeed = 60f;

    Vector3 direction = Vector3.right;

    void Start()
    {
        LanzarPelota();
    }
    void LanzarPelota()
    {
        if (Random.Range(0.0f, 1.0f) > 0.5f)
        {
            direction = Vector3.left;
        }
        else
        {
            direction = Vector3.right;
        }
        if (Random.Range(0.0f, 1.0f) > 0.5f)
        {
            direction += Vector3.up;
        }
        else
        {
            direction += Vector3.down;
        }
    }

    void Update()
    {
        transform.position += direction * Time.deltaTime * speed;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PaddlePlayer"))
        {
            direction.x = direction.x * -1;
         
            if (speed < maxBallSpeed)
            {
                speed += incrementSpeed;
            }
        }
        else if (collision.gameObject.CompareTag("Borde"))
        {
            direction.y = direction.y * -1;
        }


    }
}
