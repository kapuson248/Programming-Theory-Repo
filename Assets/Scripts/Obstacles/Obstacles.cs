using UnityEngine;

// INHERITANCE
public class Obstacles : MonoBehaviour
{
    [SerializeField]private float speed = 5f;

    private bool gameStatus;

    private void Start()
    {
        GameStatus();
    }

    private void Update()
    {
        GameStatus();

        if (gameStatus)
        {
            MoveTowards();
        }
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
    private void GameStatus()
    {
        gameStatus = GameManager.Instance.gameIsActive;
    }
}