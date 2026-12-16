using UnityEngine;

public class MysteryBoxMovement : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private float destroyX = -15f;

    private void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
        
        if(transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
    
}
