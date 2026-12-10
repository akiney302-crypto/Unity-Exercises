using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Wings))]
[RequireComponent(typeof(PlayerStatus))]
public class PlayerController : MonoBehaviour
{
    #region Fields
    [Header("Movement")]
    [SerializeField, Min(0f)] private float _moveSpeed = 5f;
    [SerializeField, Min(0f)] private float _jumpForce = 9.5f;

    [Header("Ground Check")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField, Min(0.01f)] private float _groundCheckWidth = 0.8f;
    [SerializeField, Min(0.01f)] private float _groundCheckHeight = 0.2f;
    [SerializeField] private LayerMask _groundLayer;

    [Header("References")]
    [SerializeField] private Wings _wings;
    [SerializeField] private PlayerStatus _playerStatus;
    [SerializeField] private SpriteRenderer _sprite;
    [SerializeField] private bool _spriteFlip;
    #endregion

    #region Properties
    private Rigidbody2D _rb;
    private float _horizontalInput;
    private bool _isGrounded;
    private bool _jumpRequested;
    private bool _jumpHeld;
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        if (_wings == null)
            _wings = GetComponent<Wings>();

        if (_playerStatus == null)
            _playerStatus = GetComponent<PlayerStatus>();

        if (_sprite == null)
            _sprite = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        ReadInput();
        SpriteFlip();
        CheckGround();

        _wings.SetFlightRequested(_jumpHeld, _isGrounded);
    }

    private void FixedUpdate()
    {
        Move();
        Jump();
    }

    private void ReadInput()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            _horizontalInput = 0f;
            _jumpHeld = false;
            return;
        }

        _horizontalInput = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            _horizontalInput = -1f;
        else if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            _horizontalInput = 1f;

        _jumpHeld = keyboard.spaceKey.isPressed;

        if (keyboard.spaceKey.wasPressedThisFrame)
            _jumpRequested = true;
    }

    private void CheckGround()
    {
        _isGrounded = Physics2D.OverlapBox(_groundCheck.position, new Vector2(_groundCheckWidth, _groundCheckHeight), 0f, _groundLayer) != null;
    }

    private void Move()
    {
        bool stunned = _playerStatus != null && _playerStatus.IsStunned;
        float movementMultiplier = _playerStatus != null ? _playerStatus.MovMultiplier : 1f;

        float currentSpeed = stunned ? 0f : _moveSpeed * movementMultiplier;
        _rb.linearVelocity = new Vector2(_horizontalInput * currentSpeed, _rb.linearVelocity.y);
    }

    private void SpriteFlip()
    {
        if (_sprite == null || Mathf.Approximately(_horizontalInput, 0f))
            return;

        _sprite.flipX = _spriteFlip ? _horizontalInput > 0f : _horizontalInput < 0f;
    }

    private void Jump()
    {
        bool canJump = _playerStatus == null || !_playerStatus.IsStunned;

        if (canJump && _jumpRequested && _isGrounded)
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);

        _jumpRequested = false;
    }

    private void OnDisable()
    {
        if (_wings != null)
            _wings.StopFlying();
    }

    private void OnDrawGizmosSelected()
    {
        if (_groundCheck == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(_groundCheck.position, new Vector3(_groundCheckWidth, _groundCheckHeight, 0f));
    }
    #endregion
}
