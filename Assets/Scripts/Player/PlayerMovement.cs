//Manages everything related to the player movement

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float movementSpeed = 5f;
    public float jumpForce = 5f;
    private bool canMove = true;
    private float horizontalMovement;
    private bool isGrounded;
    private Rigidbody2D rb;
    private PlayerHealth playerHealth;

    private AudioSource audioSource;
    public AudioClip jumpSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<PlayerHealth>();
        audioSource = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        if (playerHealth.IsKnockbacked())
            return;

        rb.linearVelocity = new Vector2(horizontalMovement * movementSpeed, rb.linearVelocity.y);
    }

    public void Move(InputAction.CallbackContext context)
    {
        if (playerHealth.IsKnockbacked())
            return;

        if (canMove)
        {
            horizontalMovement = context.ReadValue<Vector2>().x;
            int playerDirection = horizontalMovement > 0 ? 1 : horizontalMovement < 0 ? -1 : 0;
            if (horizontalMovement != 0)
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * playerDirection, transform.localScale.y, transform.localScale.z);
            }
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (isGrounded && canMove)
        {
            audioSource.PlayOneShot(jumpSound);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    public void SetMovementSpeed(float newSpeed)
    {
        movementSpeed = newSpeed;
    }
}
