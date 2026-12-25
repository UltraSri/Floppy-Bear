using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using NUnit.Framework;
using UnityEngine.SocialPlatforms.Impl;


public class GameOverManager : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private LeaderboardManager leaderboardManager;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;

    private bool isGameOver;

    private void Awake()
    {
        Time.timeScale = 1f;

        if(gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if(isGameOver || playerHealth == null) return;

        if(!playerHealth.IsAlive)
        {
            ShowGameOver();
        }
    }

    public void ShowGameOver()
    {
        if(isGameOver) return;
        isGameOver = true;

        if(ScoreManager.Instance != null)
        {
            ScoreManager.Instance.EndRun();
            
            if(leaderboardManager != null)
            {
               leaderboardManager.SubmitScore(ScoreManager.Instance.Score); 
            }
            
            if(finalScoreText != null)
            finalScoreText.text = "Score: " + ScoreManager.Instance.Score;

            if(bestScoreText != null)
            bestScoreText.text = "Best: " + ScoreManager.Instance.HighScore;
        }

        if(gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OpenLeaderboard()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Leaderboard");
    }
}
