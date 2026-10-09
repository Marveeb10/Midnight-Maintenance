using UnityEngine;

public class GhostMovement : MonoBehaviour
{
    // Controls how fast the Ghost moves.
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    void Awake()
    {
        // Get the Rigidbody2D attached to the Ghost.
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Read movement from WASD or the arrow keys.
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // Prevent diagonal movement from being faster.
        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        // Move the Ghost using physics.
        rb.linearVelocity = movement * moveSpeed;
    }
}