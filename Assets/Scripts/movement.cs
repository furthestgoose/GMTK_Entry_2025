using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;          
    public Rigidbody2D rb;              
    public Animator animator;            
    public SpriteRenderer spriteRenderer; 

    private Vector2 movement;            

    void Update()
    {
        // --- 1. Get Player Input ---
        movement.x = Input.GetAxisRaw("Horizontal");  // A/D or Left/Right
        movement.y = Input.GetAxisRaw("Vertical");    // W/S or Up/Down

        if (animator != null)
        {
            animator.SetFloat("Horizontal", movement.x);
            animator.SetFloat("Vertical", movement.y);
            animator.SetFloat("Speed", movement.sqrMagnitude);
        }

        // --- Flip Character Based on Direction ---
        if (movement.x < 0) // Moving left
        {
            spriteRenderer.flipX = true;
        }
        else if (movement.x > 0) // Moving right
        {
            spriteRenderer.flipX = false;
        }
    }

    void FixedUpdate()
    {
        // apply movement
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}
