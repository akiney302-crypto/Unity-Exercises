using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]

public class ItemPebble : Item
{
    #region Properties
    [Header("Impact")]
    [SerializeField, Min(0f)] private float impactForce = 10f;
    [SerializeField, Min(0f)] private float stunDuration = 1f;
    [SerializeField, Min(0f)] private float stompHeightThreshold = 10f;

    [Header("Size")]
    [SerializeField, Min(0.01f)] private float _minPebbleSize = 0.8f;
    [SerializeField, Min(0.01f)] private float _maxPebbleSize = 1.2f;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float _horizontalSpeed = 2f;

    private Rigidbody2D rb;
    private Vector3 _baseScale;
    private float _sizeMultiplier = 1f;
    private float _horizontalDirection;
    private bool _hasLanded;
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        _baseScale = transform.localScale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Collider2D other = collision.collider;

        if (other.CompareTag("Ground"))
        {
            Collected();
            return;
        }
        if (other.CompareTag("Platform"))
        {
            TryStartRolling(collision);
            return;
        }
        if(other.CompareTag("Wall") && _hasLanded)
        {
            _horizontalDirection *= -1f;
            rb.linearVelocity = new Vector2(_horizontalDirection * _horizontalSpeed, rb.linearVelocity.y);
        }

        PlayerStatus playerStatus = other.GetComponentInParent<PlayerStatus>();
        Wings playerWings = other.GetComponentInParent<Wings>();
        Rigidbody2D playerRb = other.attachedRigidbody;

        if (playerStatus == null && playerWings == null && !other.CompareTag("Player"))
            return;

        bool playerIsAbove = playerRb != null && playerRb.position.y > rb.position.y + stompHeightThreshold;
        bool playerIsFalling = playerRb != null && playerRb.linearVelocity.y <= 0f;
        {
            if (playerIsAbove && playerIsFalling)
            {
                Collected();
                return;
            }


            if (playerWings != null && playerWings.IsFlying && playerRb != null)
            {
                playerRb.AddForce(Vector2.down * impactForce * _sizeMultiplier, ForceMode2D.Impulse);
            }
            
            if (playerStatus != null)
                playerStatus.Stun(stunDuration * _sizeMultiplier);
            
            Collected();
        }


    }
    #endregion

    #region Public Methods
    public void SetSize()
    {
        float minSize=Mathf.Min(_minPebbleSize, _maxPebbleSize);
        float maxSize=Mathf.Max(_minPebbleSize, _maxPebbleSize);

        _sizeMultiplier = Random.Range(minSize, maxSize);
        transform.localScale = _baseScale * _sizeMultiplier;
    }

    #endregion

    #region Private Methods
    private void TryStartRolling(Collision2D collision)
    {
        if (_hasLanded)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                _hasLanded = true;
                _horizontalDirection = Random.value < 0.5f ? -1f : 1f;
                rb.linearVelocity = new Vector2(_horizontalDirection * _horizontalSpeed, rb.linearVelocity.y);
                return;
            }
        }
    }
    #endregion


}



