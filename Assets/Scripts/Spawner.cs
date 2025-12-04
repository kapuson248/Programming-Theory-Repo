using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject bigObstacle;
    public GameObject smallObstacle;
    public Transform[] spawnPoints = new Transform[3];

    [SerializeField] private float spawnInterval = 2f;

    void Start()
    {
        SpawnObjects();
        StartCoroutine(SpawnRoutine());
    }

    void Update()
    {
        
    }

    IEnumerator SpawnRoutine()
    {

        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnObjects();
            if (spawnInterval > 1f)
            {
                spawnInterval = spawnInterval - 0.025f;
            }
            else if (spawnInterval < 1f)
            {
                spawnInterval = 1f;
            }
        }
    }

    private void SpawnObjects()
    {
        int numToSpawn = Random.Range(1, 4);

        List<int> availableIndices = new List<int> { 0, 1, 2 };
        List<int> selectedIndices = new List<int>();

        for (int i = 0; i < numToSpawn; i++)
        {
            int randomIndexInList = Random.Range(0, availableIndices.Count);

            int spawnPointIndex = availableIndices[randomIndexInList];
            selectedIndices.Add(spawnPointIndex);

            availableIndices.RemoveAt(randomIndexInList);
        }

        int smallSquareIndex = -1;

        if (numToSpawn == 3)
        {
            int indexInSelectedList = Random.Range(0, 3);
            smallSquareIndex = selectedIndices[indexInSelectedList];
        }

        foreach (int spawnIndex in selectedIndices)
        {
            Transform spawnPoint = spawnPoints[spawnIndex];
            GameObject prefabToSpawn;

            if (spawnIndex == smallSquareIndex)
            {
                prefabToSpawn = smallObstacle;
            }
            else
            {
                prefabToSpawn = bigObstacle;
            }

            Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);
        }
    }
}