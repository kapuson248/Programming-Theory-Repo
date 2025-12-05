using UnityEngine;

// INHERITANCE
public class BigObstacle : Obstacles
{
    private static bool isRedTurn = true;

    public Material material1;
    public Material material2;

    private void Awake()
    {
        Renderer renderer = GetComponent<Renderer>();
        Material obstacleMaterial;

        if (isRedTurn)
        {
            obstacleMaterial = material1;
        }
        else
        {
            obstacleMaterial = material2;
        }

        renderer.material = obstacleMaterial;
        isRedTurn = !isRedTurn;
    }

    private void Start()
    {
        BigObstacleMove(0.5f);
    }

    private void BigObstacleMove(float position)
    {
        Vector3 currentPosition = transform.position;
        currentPosition.y = position;
        transform.position = currentPosition;
    }
}