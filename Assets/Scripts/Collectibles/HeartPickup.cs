using UnityEngine;

public class HeartPickup : MonoBehaviour
{
    [SerializeField] private int healAmount = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Heart touched: " + other.name + " tag: " + other.tag);
        if(!other.CompareTag("Player"))
        return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        Debug.Log("Found PlayerHealth: " + (health != null));
        
        if(health != null)
        {
            health.AddHeart(healAmount);
            
            if(NotificationManager.Instance != null)
            {
                NotificationManager.Instance.Show("+1 heart", Color.red);
            }
            
            Destroy(gameObject);
        }
    }
}
