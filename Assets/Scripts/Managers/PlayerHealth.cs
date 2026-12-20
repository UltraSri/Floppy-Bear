using System;
using System.Collections;
using System.Reflection;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Range(1, 3)] private int maxHearts = 3;
    [SerializeField] private Image heart1;
    [SerializeField] private Image heart2;
    [SerializeField] private Image heart3;

    private int currentHearts;

    [SerializeField] private SpriteRenderer shipSprite;
    [SerializeField, Range(0.1f, 1f)] private float ghostAlpha = 0.4f;

    private bool isGhost;
    private Coroutine ghostRoutine;
    private Color originalColor;
    private int playerLayer;
    private int asteroidLayer;


    public bool IsAlive => currentHearts > 0;

    private void Awake()
    {
        maxHearts = Mathf.Clamp(maxHearts, 1, 3);
        currentHearts = maxHearts;
        if(shipSprite == null) shipSprite = GetComponentInChildren<SpriteRenderer>();
        if(shipSprite != null) originalColor = shipSprite.color;
        playerLayer = LayerMask.NameToLayer("Player");
        asteroidLayer = LayerMask.NameToLayer("Asteroid");

        if(playerLayer < 0 || asteroidLayer < 0)
        {
            Debug.LogError("Missing layer. Create layers named exactly 'Player' and 'Asteroid'.", this);
        }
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

        if(isGhost)
        {
            return;
        }

        currentHearts = Mathf.Max(0, currentHearts - amount);
        UpdateHeartDisplay();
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

    public void AddHeart(int amount)
    {
        if(amount<= 0 || !IsAlive) return;
        
        currentHearts = Mathf.Min(currentHearts + amount, maxHearts);
        UpdateHeartDisplay();
        Debug.Log("Hearts: " + currentHearts);
    }

    public void ActivateGhost(float duration)
    {
        if(ghostRoutine != null)
        {
            StopCoroutine(ghostRoutine);
        }

        ghostRoutine = StartCoroutine(GhostRoutine(duration));
    }

    private IEnumerator GhostRoutine(float duration)
{
    isGhost = true;

    if (shipSprite != null)
    {
        Color faded = originalColor;
        faded.a = ghostAlpha;
        shipSprite.color = faded;
    }

    bool layersValid = playerLayer >= 0 && asteroidLayer >= 0;

    if(layersValid)
        {
            Physics2D.IgnoreLayerCollision(playerLayer, asteroidLayer, true);
        }

        float remaining = duration;

        while (remaining > 0f)
        {
            if(NotificationManager.Instance != null)
            {
                NotificationManager.Instance.ShowTimer("Ghost", remaining, Color.cyan);
            }

            remaining -= Time.deltaTime;
            yield return null;
        }

    isGhost = false;

    if (layersValid)
    {
        Physics2D.IgnoreLayerCollision(playerLayer, asteroidLayer, false);
    }

    if (shipSprite != null)
    {
        shipSprite.color = originalColor;
    }

    if(NotificationManager.Instance != null)
        {
            NotificationManager.Instance.HideTimer();
        }

    ghostRoutine = null;
}

    private void OnDisable()
    {
        if(playerLayer >= 0 && asteroidLayer >= 0)
        {
            Physics2D.IgnoreLayerCollision(playerLayer, asteroidLayer, false);
        }
    }

    public bool IsDead => currentHearts <= 0;
}
