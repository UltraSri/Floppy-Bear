using UnityEngine;

public class AsteroidMovement : MonoBehaviour
{
    [SerializeField] private float speed = 4f;

    private Rigidbody2D rb;
    private Camera mainCamera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + Vector2.left * speed * Time.fixedDeltaTime);

        float cameraLeftEdge = mainCamera.transform.position.x
         - mainCamera.orthographicSize * mainCamera.aspect;

         if(rb.position.x < cameraLeftEdge - 3f)
        {
            Destroy(gameObject);
        }
    }
}
