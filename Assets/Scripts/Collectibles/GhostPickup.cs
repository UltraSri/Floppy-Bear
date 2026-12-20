using UnityEngine;

public class GhostPickup : MonoBehaviour
{
    [SerializeField] private float duration = 5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if(health != null)
        {
            health.ActivateGhost(duration);

            if(NotificationManager.Instance != null)
            {
                NotificationManager.Instance.Show("Ghost Mode!", Color.mediumPurple);
            }
            Destroy(gameObject);
        }
    }
}
