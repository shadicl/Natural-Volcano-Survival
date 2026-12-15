using UnityEngine;
using System.Collections.Generic;

public class ObstacleController : MonoBehaviour
{

    [SerializeField] private GameObject[] obstacles;
    [SerializeField] private Transform floor;

    [SerializeField] private int obstacleCount = 25;
    [SerializeField] private float minDistance = 20f;
    [SerializeField] private float maxDistance = 30f;
    [SerializeField] private float startingOffset = 10f;

    private List<GameObject> spawnedObstacles = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnObstacles();
    }

    private void SpawnObstacles()
    {

        Collider2D floorCollider = floor.GetComponent<Collider2D>();

        float currentX = floorCollider.bounds.min.x / 2f + startingOffset;
        float floorTop = floorCollider.bounds.max.y;
        float floorEnd = floorCollider.bounds.max.x;

        for (int i = 0; i < obstacleCount; i++)
        {
            int randomIndex = Random.Range(0, obstacles.Length);

            float distance = Random.Range(minDistance, maxDistance);
            currentX += distance;

            if (currentX > floorEnd)
            {
                break;
            }

            GameObject obstacle = Instantiate(
                obstacles[randomIndex],
                new Vector3(currentX, floorTop, 0),
                Quaternion.identity
            );

            spawnedObstacles.Add(obstacle);

            SpriteRenderer sprite = obstacle.GetComponent<SpriteRenderer>();

            if (sprite != null)
            {
                float verticalOffset = floorTop - sprite.bounds.min.y;

                obstacle.transform.position += new Vector3(0, verticalOffset, 0);
            }
        }
    }

    private void ClearObstacles()
    {
        foreach (GameObject obstacle in spawnedObstacles)
        {
            Destroy(obstacle);
        }

        spawnedObstacles.Clear();
    }

    public void RegenerateObstacles()
    {
        ClearObstacles();
        SpawnObstacles();
    }
}
