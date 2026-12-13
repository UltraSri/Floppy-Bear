using UnityEngine;

public class HeartSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject asteroidPrefab;
    [SerializeField] private Camera mainCamera;

    [Header("Spawning")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnDistance = 2f;
    [SerializeField] private float verticalPadding = 1f;

    private float spawnTimer
}
