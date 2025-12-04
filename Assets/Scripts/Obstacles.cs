using UnityEngine;

public class Obstacles : MonoBehaviour
{
    [SerializeField]private float speed = 5f;

    void Start()
    {
        
    }


    void Update()
    {
        Vector3 currentPosition = transform.position;
        currentPosition.z += -speed * Time.deltaTime;
        transform.position = currentPosition;
    }
}
