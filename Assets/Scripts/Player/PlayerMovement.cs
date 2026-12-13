using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float flapSpeed = 7f;
    private EnergyManager energyManager;
    private PlayerHealth playerHealth;
    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        energyManager = FindAnyObjectByType<EnergyManager>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (energyManager == null || !energyManager.HasEnergy()
            || playerHealth == null || playerHealth.IsDead)
        {
            return;
        }
        
        bool flapPressed =
        (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
        (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
        (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame);

        if (flapPressed)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, flapSpeed);
        }
    }
}
