using System.Runtime.CompilerServices;
using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    [SerializeField]
    ScoreManager scoreManager;
    float originalSpeed;
    [SerializeField]
    float speed = 2.0f;
    [SerializeField]
    float incrementSpeed = 0.3f;
    [SerializeField]
    float maxBallSpeed = 60f;

    public AudioClip audioClip;
    public AudioSource audioSource;


    Vector3 direction = Vector3.right;

    void Start()
    {
        originalSpeed = speed;

        LanzarPelota();
    }
    void LanzarPelota()
    {
        speed = originalSpeed;
        transform.position = Vector3.up;
        direction = Vector3.zero;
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
        audioSource.PlayOneShot(audioClip);


    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Porteria1"))
        {
            LanzarPelota();
            Debug.Log("Pelota entra en porteria1" + other.gameObject.name);
            scoreManager.PlayerTwoScore();
        }
        else if (other.CompareTag("Porteria2"))
        {
            LanzarPelota();
            Debug.Log("Pelota entra en porteria1" + other.gameObject.name);
            scoreManager.PlayerOneScore();
        }
    }
}
