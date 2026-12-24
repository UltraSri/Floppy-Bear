using UnityEngine;

public class AsteroidMovement : MonoBehaviour
{
   [SerializeField] private float speed = 4f;
   [SerializeField] private float destroyX = -15f;
   [SerializeField] private int damagePerHit = 1;
   [SerializeField] private DifficultyManager difficultyManager;

    private void Update()
    {
        float currentSpeed = speed * difficultyManager.SpeedMultiplier;

        transform.position += Vector3.left * currentSpeed * Time.deltaTime;

        if(transform.position.x < destroyX)
         {
             Destroy(this.gameObject);
         }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("The Player object needs a PlayerHealth component.", collision.gameObject);
            return;
        }

        playerHealth.TakeDamage(damagePerHit);
    }

    public void SetDifficultyManager(DifficultyManager manager)
    {
        difficultyManager = manager;
    }
}
