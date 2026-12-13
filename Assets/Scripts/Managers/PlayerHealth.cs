using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHearts = 3;
    [SerializeField] private Text heartDisplay;

    private int currentHearts;

    public bool IsAlive => currentHearts > 0;

    private void Awake()
    {
        maxHearts = Mathf.Max(1, maxHearts);
        currentHearts = maxHearts;
        UpdateHeartDisplay();
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("Damage amount must be greater than zero.", this);
            return;
        }

        if (!IsAlive)
        {
            return;
        }

        currentHearts = Mathf.Max(0, currentHearts - amount);
        UpdateHeartDisplay();

        if (!IsAlive)
        {
            PlayerMovement playerMovement = GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.enabled = false;
            }

            Rigidbody2D playerBody = GetComponent<Rigidbody2D>();
            if (playerBody != null)
            {
                playerBody.simulated = false;
            }
        }
    }

    private void UpdateHeartDisplay()
    {
        if (heartDisplay != null)
        {
            heartDisplay.text = new string('\u2665', currentHearts)
                + new string('\u2661', maxHearts - currentHearts);
        }
    }
}
