using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public float spawnInterval = 3f; // Увеличенный интервал для оптимизации
    public float spawnPositionX = 20f;
    public float spawnPositionY = 0f;
    public float spawnRangeZ = 2.5f;
    public float speed = 5f;
    private ObjectPool obstaclePool;

    void Start()
    {
        Debug.Log("Spawner Start: Starting to spawn obstacles...");
        // Настраиваем пул для препятствий
        GameObject obstaclePoolObj = new GameObject("ObstaclePool");
        obstaclePool = obstaclePoolObj.AddComponent<ObjectPool>();
        obstaclePool.prefab = obstaclePrefabs[0]; // Если у тебя несколько префабов, создай отдельный пул для каждого
        obstaclePool.poolSize = 5;

        InvokeRepeating("SpawnObject", 0f, spawnInterval);
    }

    void SpawnObject()
    {
        Debug.Log("SpawnObject: Attempting to spawn an object...");
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
        {
            Debug.LogError("Obstacle Prefabs array is empty! Please assign prefabs in the Inspector.");
            return;
        }

        float zPosition = 0f;
        Vector3 spawnPosition = new Vector3(spawnPositionX, spawnPositionY, zPosition);

        // Спавним только препятствия
        GameObject obstacle = obstaclePool.GetObject();
        obstacle.transform.position = spawnPosition;
        obstacle.transform.rotation = Quaternion.identity;
        Obstacle obstacleScript = obstacle.GetComponent<Obstacle>();
        if (obstacleScript == null) obstacleScript = obstacle.AddComponent<Obstacle>();
        obstacleScript.speed = speed;
        Debug.Log($"Spawned obstacle at position: {spawnPosition}");
    }

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }
}