using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private int points = 50;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Player")) return;

        if(ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(points);
        }

        if(StarCreditManager.Instance != null)
        {
            StarCreditManager.Instance.AddStarCredits(1);
        }

        if(NotificationManager.Instance != null)
        {
            NotificationManager.Instance.Show("+" + points, Color.yellow);
        }

        Destroy(gameObject);
    }
}
