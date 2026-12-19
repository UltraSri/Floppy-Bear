using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private float pointsPerSecond = 10f;

    private float score;
    private int multiplier = 1;
    
    [SerializeField] private TextMeshProUGUI highScoreText;

    private const string HighScoreKey = "HighScore";
    private int highScore;
    private bool runEnded;

    public int Score => Mathf.FloorToInt(score);

    public int HighScore => highScore;

    private void Awake()
    {
        Instance = this;
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        UpdateScoreDisplay();
    }

    private void Update()
    {
        if(playerHealth != null && !playerHealth.IsAlive)
        {
            EndRun();
            return;
        }

        score += pointsPerSecond * multiplier * Time.deltaTime;
        UpdateScoreDisplay();
    }
    
    public void EndRun()
    {
        if(runEnded) return;
        runEnded = true;

        if(Score > highScore)
        {
            highScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }

        UpdateScoreDisplay();
    }

    public void AddScore(int points)
    {
        if(runEnded) return;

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

        if(highScoreText != null)
        {
            highScoreText.text = "Best: " + Mathf.Max(highScore, Score);
        }
    }
}
