using UnityEngine;

public class HeartSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask asteroidLayer;

    [Header("Spawning")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnDistance = 2f;
    [SerializeField] private float verticalPadding = 1f;
    [SerializeField] private float checkRadius = 0.5f;
    [SerializeField] private int maxSpawnAttempts = 10;

    private float spawnTimer;

    private void Awake()
    {
        if(mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        if(heartPrefab == null || mainCamera == null)
        return;

        spawnTimer += Time.deltaTime;

        if(spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnEnergy();
        }
    }

    private void SpawnEnergy()
    {
        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;

        float spawnX = mainCamera.transform.position.x 
        + halfWidth + spawnDistance;

        float minimumY = mainCamera.transform.position.y 
        + halfHeight - verticalPadding;

        float maximumY = mainCamera.transform.position.y 
        + halfHeight - verticalPadding;

        Vector2 spawnPosition = Vector2.zero;

        bool validPosition = false;

        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            float randomY = Random.Range(minimumY, maximumY);

            spawnPosition = new Vector2(spawnX, randomY);

            if(IsValidSpawnPosition(spawnPosition))
            {
                validPosition = true;
                break;
            }
        }

        if(!validPosition)
        return;

        Instantiate(heartPrefab, spawnPosition, Quaternion.identity);

    }

    private bool IsValidSpawnPosition(Vector2 position)
    {
        Collider2D hit = Physics2D.OverlapCircle(position, checkRadius, asteroidLayer);

        return hit == null;
    }
}
