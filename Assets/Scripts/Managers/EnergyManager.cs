using Unity.Hierarchy.Editor;
using UnityEngine;
using UnityEngine.UI;

public class EnergyManager : MonoBehaviour
{
   [SerializeField] private GameOverManager gameOverManager;

   [Header("Energy Settings")]
   [SerializeField] private float maxEnergy = 100f;
   [SerializeField] private float currentEnergy = 100f;
   [SerializeField] private float energyDrainRate = 5f;

   [Header("UI")]
   [SerializeField] private Slider energyBar;


   private void Start()
    {
        currentEnergy = maxEnergy;
    }

    public void AddEnergy(float amount)
    {
        if(gameOverManager != null)
        {
            gameOverManager.ShowGameOver();
        }
        currentEnergy += amount;
        currentEnergy = Mathf.Clamp(currentEnergy, 0f, maxEnergy);
    }
    
    private void Update()
    {
        if(currentEnergy > 0f)
        {
            currentEnergy -= energyDrainRate * Time.deltaTime;
            currentEnergy = Mathf.Max(currentEnergy, 0f);
        }

        energyBar.value = currentEnergy;
    }

    public bool HasEnergy()
    {
        return currentEnergy > 0f;
    }
}
