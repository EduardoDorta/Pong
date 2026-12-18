using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField]
    KeyCode directionUp, directionDown;
    [SerializeField]
    float speed = 2.0f;
    void Start()
    {
        
    }

   
    void Update()
    {
        if(Input.GetKey(directionUp))
        {
            transform.position += Vector3.up * Time.deltaTime * speed;
        }
        else if(Input.GetKey(directionDown))
        {
            transform.position += Vector3.down * Time.deltaTime * speed;
        }
    }
}
