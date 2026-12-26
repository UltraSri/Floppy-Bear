using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;
using TMPro;
using System;
using Unity.Hierarchy.Editor;
using UnityEngine.SocialPlatforms.Impl;

public class LeaderboardManager : MonoBehaviour
{
    private const string leaderboardId = "floppyspace_highscores";

    [Header("Leaderboard UI")]
    [SerializeField] private Transform content;
    [SerializeField] private TMP_Text entryPrefab;
    [SerializeField] private TMP_Text statusText;

    private async System.Threading.Tasks.Task InitializeServices()
    {
        if(UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }

        if(!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    public async void SubmitScore(int score)
    {
        try
        {
            await InitializeServices();

            await LeaderboardsService.Instance.AddPlayerScoreAsync(leaderboardId, score);

            Debug.Log("Score submitted succesfully!");
        }
        catch(Exception e)
        {
            Debug.LogError("Score submission failed: " + e);
        }
    }

    private void Start()
    {
        if(content != null && entryPrefab != null)
        {
            LoadLeaderboard();
        }
    }

    public async void LoadLeaderboard()
    {
        if(content == null || entryPrefab == null)
        {
            Debug.LogError("Leaderboard UI references are missing!");
            return;
        }

        if(statusText != null)
        statusText.text = "Loading scores...";

        foreach(Transform child in content)
        {
            Destroy(child.gameObject);
        }

        try
        {
            await InitializeServices();

            var scores = await LeaderboardsService.Instance.GetScoresAsync(leaderboardId, new GetScoresOptions { Limit = 10 });

            if(scores.Results.Count == 0)
            {
                if(statusText != null)
                statusText.text = "No scores yet . Be the first!";
                return;
            }

            foreach(var entry in scores.Results)
            {
                TMP_Text row = Instantiate(entryPrefab, content);

                string playerName = string.IsNullOrEmpty(entry.PlayerName)
                ? "Pilot " + entry.PlayerId.Substring(0,Mathf.Min(6, entry.PlayerId.Length)) : entry.PlayerName;

                row.text = "#" + (entry.Rank + 1) + "     " + playerName + "               " + entry.Score.ToString("0");
            }

            if(statusText != null)
            statusText.text = "Top 10 Players";
        }
        catch(Exception e)
        {
            Debug.LogError("Leaderboard loading failed: " + e);

            if(statusText != null)
            {
                statusText.text = "Could not load leaderboard. Try again.";
            }
        }
    }
    
}
