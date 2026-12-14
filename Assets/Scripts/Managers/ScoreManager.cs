using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private float pointsPerSecond = 10f;

    private float score;
    private int multiplier = 1;

    public int Score => Mathf.FloorToInt(score);

    private void Awake()
    {
        Instance = this;
        UpdateScoreDisplay();
    }

    private void Update()
    {
        if(playerHealth != null && !playerHealth.IsAlive) return;

        score += pointsPerSecond * multiplier * Time.deltaTime;
        UpdateScoreDisplay();
    }

    public void AddScore(int points)
    {
        score += points * multiplier;
        UpdateScoreDisplay();
    }

    public void SetMultiplier(int value)
    {
        multiplier = Mathf.Max(1, value);
    }

    private void UpdateScoreDisplay()
    {
        if(scoreText != null)
        {
            scoreText.text = "Score: " + Score;
        }
    }
}
