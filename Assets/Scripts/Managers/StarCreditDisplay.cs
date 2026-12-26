using UnityEngine;
using TMPro;

public class StarCreditDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text creditText;

    private void Update()
    {
        UpdateDisplay();
    }

    private void OnEnable()
    {
        if(StarCreditManager.Instance != null)
        {
            StarCreditManager.Instance.OnCreditsChanged += UpdateDisplay;
        }

        UpdateDisplay();
    }

    private void OnDisable()
    {
        if(StarCreditManager.Instance != null)
        {
            StarCreditManager.Instance.OnCreditsChanged -= UpdateDisplay;
        }
    }
    public void UpdateDisplay()
    {
        if(StarCreditManager.Instance != null)
        {
            creditText.text = "Stars: " + StarCreditManager.Instance.StarCredits;
        }
    }
}
