using UnityEngine;

public class MysteryBoxPickup : MonoBehaviour
{
    [Header("Outcome Weights")]
    [SerializeField] private int heartWeight = 2;
    [SerializeField] private int ghostWeight = 3;
    [SerializeField] private int bonusPointsWeight = 5;
    [SerializeField] private int badWeight = 2;

    [Header("Outcome Settings")]
    [SerializeField] private float ghostDuration = 5f;
    [SerializeField] private int bonusPoints = 200;
    [SerializeField] private int badDamage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if(health == null) return;

        int total = heartWeight + ghostWeight + bonusPointsWeight + badWeight;
        if(total <= 0) return;

        int roll = Random.Range(0, total);

        if(roll < heartWeight)
        {
            health.AddHeart(1);
            if(NotificationManager.Instance != null)
            {
                NotificationManager.Instance?.Show("Mystery Box: +1 heart", Color.red);
            }
        }
        else if (roll < heartWeight + ghostWeight)
        {
            health.ActivateGhost(ghostDuration);
            if(NotificationManager.Instance != null)
            {
                NotificationManager.Instance?.Show("Mystery Box: Ghost Mode", Color.mediumPurple);
            }
        }
        else if(roll < heartWeight + ghostWeight + bonusPointsWeight)
        {
            if(ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(bonusPoints);
            }
            if(NotificationManager.Instance != null)
            {
                NotificationManager.Instance?.Show("Mystery Box: Bonus Points", Color.yellow);
            }
        }
        else
        {
            health.TakeDamage(badDamage);
            if(NotificationManager.Instance != null)
            {
                NotificationManager.Instance?.Show("Mystery Box: Ouch", Color.darkOliveGreen);
            }
        }

        Destroy(gameObject);
    } 
}
