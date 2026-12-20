using UnityEngine;

public class OutOfBoundsDeath : MonoBehaviour
{
    [SerializeField] private GameOverManager gameOverManager;
    [SerializeField] private bool checkTop = false;
    [SerializeField] private float margin = 0.05f;

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;

        if(cam == null)
        {
            Debug.LogError("No MainCamera found.", this);
        }

        if(gameOverManager == null)
        {
            gameOverManager = FindAnyObjectByType<GameOverManager>();
        }
    }

    private void Update()
    {
        if(cam == null || gameOverManager == null) return;

        float y = cam.WorldToViewportPoint(transform.position).y;

        bool fellOffBottom = y < -margin;
        bool flewOffTop = checkTop && y > 1f + margin;

        if(fellOffBottom || flewOffTop)
        {
            gameOverManager.ShowGameOver();
        }
    }
}
