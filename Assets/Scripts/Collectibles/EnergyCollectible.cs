using UnityEngine;

public class EnergyCollectible : MonoBehaviour
{
    [SerializeField] private float energyAmount = 20f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            EnergyManager energyManager = FindAnyObjectByType<EnergyManager>();

            if(energyManager != null)
            {
                energyManager.AddEnergy(energyAmount);
                Destroy(gameObject);
            }
        }
    }
    }
