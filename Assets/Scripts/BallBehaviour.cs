using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    [SerializeField]
    float speed = 2.0f;

    Vector3 direction = Vector3.right;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Random.Range(0.0f,1.0f) > 0.5f)
        {
            direction = Vector3.left;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += direction * Time.deltaTime * speed;
    }
    private void OnCollisionEnter(Collision collision)
    {
        
    }
}
