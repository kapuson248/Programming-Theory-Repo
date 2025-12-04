using UnityEngine;

public class Obstacles : MonoBehaviour
{
    [SerializeField]private float speed = 5f;

    void Update()
    {
        MoveTowards();
        
    }

    private void MoveTowards()
    {
        if (transform.position.z < -5)
        {
            Destroy(gameObject);
        }
        Vector3 currentPosition = transform.position;
        currentPosition.z += -speed * Time.deltaTime;
        transform.position = currentPosition;
    }
}