using UnityEngine;

public class StarCreditManager : MonoBehaviour
{
    public static StarCreditManager Instance;

    public int StarCredits { get; private set; }
    public System.Action OnCreditsChanged;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        StarCredits = PlayerPrefs.GetInt("StarCredits", 0);
    }

    public void AddStarCredits(int amount)
    {
        StarCredits += amount;

        PlayerPrefs.SetInt("StarCredits", StarCredits);
        PlayerPrefs.Save();
        OnCreditsChanged?.Invoke();

        Debug.Log("Star Credits: " + StarCredits);
    }

    public bool SpendStarCredits(int amount)
    {
        if(amount <= 0 || StarCredits < amount)
        return false;

        StarCredits -= amount;

        PlayerPrefs.SetInt("StarCredits", StarCredits);
        PlayerPrefs.Save();

        OnCreditsChanged?.Invoke();

        return true;
    }
}
