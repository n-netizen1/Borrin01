using UnityEngine;
using UnityEngine.InputSystem;

public class Playermove : MonoBehaviour
{
    private Rigidbody2D rbD2;
    private SpriteRenderer spriteRenderer;

    public float moveSpeed = 5f;

    private float horizontalMovement;

    void Start()
    {
        rbD2 = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        rbD2.linearVelocity = new Vector2(
            horizontalMovement * moveSpeed,
            rbD2.linearVelocity.y
        );
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;

        if (horizontalMovement > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalMovement < 0)
        {
            spriteRenderer.flipX = true;
        }
    }
}