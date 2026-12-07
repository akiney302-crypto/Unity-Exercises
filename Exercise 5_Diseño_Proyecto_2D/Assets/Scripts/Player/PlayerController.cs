using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Wings))]
[RequireComponent(typeof(PlayerStatus))]
public class PlayerController : MonoBehaviour
{
    #region Fields
    [Header("Movement")]
    [SerializeField,Min(0f)] private float moveSpeed = 5f;
    [SerializeField,Min(0f)] private float jumpForce = 9.5f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField,Min(0.01f)] private float groundCheckWidth = 0.8f;
    [SerializeField, Min(0.01f)] private float groundCheckHeight = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("References")]
    [SerializeField] private Wings wings;
    [SerializeField] private PlayerStatus playerStatus;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private bool spriteFlip;
    #endregion



    #region Properties
    private Rigidbody2D rb;
    private float horizontalInput;
    private bool isGrounded;
    private bool jumpRequested;
    private bool jumpHeld;
    #endregion


    #region Unity Callbacks
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (wings == null)
            wings = GetComponent<Wings>();

        if (playerStatus == null)
            playerStatus = GetComponent<PlayerStatus>();

        if (sprite == null)
            sprite = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        ReadInput();
        SpriteFlip();
        CheckGround();

        wings.SetFlightRequested(jumpHeld, isGrounded);
    }

    private void FixedUpdate()
    {
        Move();
        Jump();
    }

    private void ReadInput()
    {
        Keyboard keyboard = Keyboard.current;

        if(keyboard == null)
        { 
            horizontalInput = 0f;
            jumpHeld = false;
            return; 
        }

        horizontalInput = 0f;


        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            horizontalInput = -1f;

        else if(keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            horizontalInput = 1f;
        
        jumpHeld = keyboard.spaceKey.isPressed;

        if (keyboard.spaceKey.wasPressedThisFrame)
            jumpRequested = true;
    }

    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapBox(groundCheck.position, new Vector2(groundCheckWidth, groundCheckHeight), 0f, groundLayer) != null;
    }

    private void Move()
    {
        bool stunned = playerStatus != null && playerStatus.IsStunned;
        float movementMultiplier = playerStatus != null ? playerStatus.MovMultiplier : 1f;

        float currentSpeed = stunned ? 0f : moveSpeed * movementMultiplier;
        rb.linearVelocity = new Vector2(horizontalInput * currentSpeed, rb.linearVelocity.y);
    }

    private void SpriteFlip()
    {
        if (sprite == null || Mathf.Approximately(horizontalInput, 0f))
            return;

        sprite.flipX = spriteFlip ? horizontalInput > 0f : horizontalInput < 0f;
    }

    private void Jump()
    {
        bool canJump = playerStatus == null || !playerStatus.IsStunned;

        if(canJump && jumpRequested && isGrounded)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        jumpRequested = false;
    }

    private void OnDisable()
    {
        if (wings != null)
            wings.StopFlying();
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheck.position, new Vector3(groundCheckWidth, groundCheckHeight, 0f));
    }
    #endregion
}
