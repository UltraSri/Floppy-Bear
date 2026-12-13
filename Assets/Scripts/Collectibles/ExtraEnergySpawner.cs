using UnityEngine;

public class ExtraEnergySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject extraEnergyPrefab;
    [SerializeField] private Camera mainCamera;

    [Header("Spawning")]
    [SerializeField] private float spawnInterval;
    [SerializeField] private float spawnDistance;
    [SerializeField] private float verticalPadding;

    [Header("Spawn Collision")]
    [SerializeField] private LayerMask asteroidLayer;
    [SerializeField] private float checkRadius = 1.5f;
    [SerializeField] private int maxSpawnAttempts = 20;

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
        if(extraEnergyPrefab == null || mainCamera == null)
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
        float halfHieght = mainCamera.orthographicSize;
        float halfWidth = halfHieght * mainCamera.aspect;

        float spawnX = mainCamera.transform.position.x 
        + halfWidth + spawnDistance;

        float minimumY = mainCamera.transform.position.y 
        - halfHieght + verticalPadding;

        float maximumY = mainCamera.transform.position.y 
        + halfHieght - verticalPadding;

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

        Instantiate(extraEnergyPrefab, spawnPosition, Quaternion.identity);
    }

    private bool IsValidSpawnPosition(Vector2 position)
    {
        Collider2D hit = Physics2D.OverlapCircle(position, checkRadius, asteroidLayer);

        return hit == null;
    }
}
