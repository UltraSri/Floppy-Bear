using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    [Header("Difficulty Settings")]
    [SerializeField] private float speedIncreaseRate = 0.2f;
    [SerializeField] private float maximumSpeedMultiplier = 3f;

    public float SpeedMultiplier { get; private set; } = 1f;

    private void Update()
    {
        SpeedMultiplier += speedIncreaseRate * Time.deltaTime;

        SpeedMultiplier = Mathf.Min(SpeedMultiplier, maximumSpeedMultiplier);
    }
}
