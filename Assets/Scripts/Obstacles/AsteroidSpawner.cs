using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
   [Header("References")]
   [SerializeField] private GameObject asteroidPrefab;
   [SerializeField] private Camera mainCamera;

   [Header("Spawning")]
   [SerializeField] private float spawnInterval = 2f;
   [SerializeField] private float spawnDistance = 2f;
   [SerializeField] private float verticalPadding = 0.7f;

   private float spawnTimer;

   private void Awake()
    {
        if(mainCamera == null)
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if(asteroidPrefab == null || mainCamera == null)
        return;

        spawnTimer += Time.deltaTime;
        Debug.Log("Spawn Timer: "+ spawnTimer);

        if(spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnAsteroid();
        }
    }

    private void OnDisable()
    {
        Debug.LogWarning("Spawner Component Disabled!");
    }

    private void OnDestroy()
    {
        Debug.LogError("Spawner Destroyed. Object: "+ gameObject.name);
    }

    private void SpawnAsteroid()
    {
        float halfHieght = mainCamera.orthographicSize;
        float halfWidth = halfHieght * mainCamera.aspect;

        float spawnX = mainCamera.transform.position.x
         + halfWidth + spawnDistance;

        float minimumY = mainCamera.transform.position.y 
        - halfHieght + verticalPadding;

        float maximumY = mainCamera.transform.position.y 
        + halfHieght - verticalPadding;

        float randomY = Random.Range(minimumY, maximumY);

        Vector3 spawnPosition = new Vector3(spawnX, randomY, 0f);

        Instantiate(asteroidPrefab, spawnPosition, Quaternion.identity);
    }
}
