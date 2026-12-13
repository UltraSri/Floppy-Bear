using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Range(1, 3)] private int maxHearts = 3;
    [SerializeField] private Image heart1;
    [SerializeField] private Image heart2;
    [SerializeField] private Image heart3;

    private int currentHearts;

    public bool IsAlive => currentHearts > 0;

    private void Awake()
    {
        maxHearts = Mathf.Clamp(maxHearts, 1, 3);
        currentHearts = maxHearts;
        ValidateHeartImages();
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
        SetHeartVisible(heart1, currentHearts >= 1);
        SetHeartVisible(heart2, currentHearts >= 2);
        SetHeartVisible(heart3, currentHearts >= 3);
    }

    private void SetHeartVisible(Image heart, bool visible)
    {
        if (heart == null)
        {
            return;
        }

        heart.gameObject.SetActive(visible);
    }

    private void ValidateHeartImages()
    {
        if (heart1 == null)
        {
            Debug.LogError("Assign the heart1 Image in the PlayerHealth Inspector.", this);
        }

        if (heart2 == null)
        {
            Debug.LogError("Assign the heart2 Image in the PlayerHealth Inspector.", this);
        }

        if (heart3 == null)
        {
            Debug.LogError("Assign the heart3 Image in the PlayerHealth Inspector.", this);
        }
    }
}
