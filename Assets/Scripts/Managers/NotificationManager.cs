using UnityEngine;
using System.Collections;
using TMPro;
using System.Threading;

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance {get; private set; }

    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private float holdTime = 1f;
    [SerializeField] private float fadeTime = 0.5f;
    [SerializeField] private float floatDistance = 40f;
    [SerializeField] private TextMeshProUGUI timerText;

    private Coroutine routine;
    private Vector2 startPosition;

    private void Awake()
    {
        Instance = this;

        if(timerText != null)
        {
            timerText.gameObject.SetActive(false);
        }

        if(messageText != null)
        {
            startPosition = messageText.rectTransform.anchoredPosition;
            SetAlpha(0f);
        }
    }

    public void Show(string message)
    {
        Show(message, Color.white);
    }

    public void Show(string message, Color color)
    {
        if(messageText == null) return;

        if(routine != null)
        {
            StopCoroutine(routine);
        }

        routine = StartCoroutine(ShowRoutine(message, color));
    }

    private IEnumerator ShowRoutine(string message, Color color)
    {
        messageText.text = message;
        messageText.color = color;
        messageText.rectTransform.anchoredPosition = startPosition;

        float total = holdTime + fadeTime;
        float elapsed = 0f;

        while(elapsed < total)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = elapsed / total;
            messageText.rectTransform.anchoredPosition = 
            startPosition + Vector2.up * (floatDistance * t);

            if(elapsed > holdTime)
            {
                float fadeProgress = (elapsed - holdTime) / fadeTime;
                SetAlpha(1f - fadeProgress);
            }

            yield return null;
        }

        SetAlpha(0f);
        routine = null;
    }

    private void SetAlpha(float alpha)
    {
        Color c = messageText.color;
        c.a = alpha;
        messageText.color = c;
    }

    public void ShowTimer(string label, float secondsLeft, Color color)
    {
        if(timerText == null) return;

        if(!timerText.gameObject.activeSelf)
        {
            timerText.gameObject.SetActive(true);
        }

        timerText.color = color;
        timerText.text = label + ": " + secondsLeft.ToString("0.0") + "s";
    }

    public void HideTimer()
    {
        if(timerText == null) return;

        timerText.gameObject.SetActive(false);
    }
}
