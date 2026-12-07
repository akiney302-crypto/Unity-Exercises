using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class ItemSunRay : Item
{
    #region Properties
    [Header("Energy")]
    [SerializeField, Min(0f)] private float energyAmount = 10f;
    [SerializeField] private bool clearsWetStatus = true;

    [Header("Movement")]
    [SerializeField,Min(0f)] private float _horizontalSpeed = 2f;
    [SerializeField,Min(0f)] private float _maxFallSpeed = 2f;

    private Rigidbody2D rb;
    private float _horizontalDirection;
    #endregion


    #region Unity Callbacks
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        _horizontalDirection = Random.value < 0.5f ? -1f : 1f;        
    }

    private void FixedUpdate()
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.x = _horizontalDirection * _horizontalSpeed;

        if (velocity.y < -_maxFallSpeed)
            velocity.y = -_maxFallSpeed;
        
        rb.linearVelocity = velocity;
    }
    

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Collider2D other = collision.collider;

        if (other.CompareTag("Wall"))
        {
            _horizontalDirection = transform.position.x < other.transform.position.x ? -1f : 1f;            
            return;
        }

        PlayerEnergy playerEnergy = other.GetComponentInParent<PlayerEnergy>();

        if (playerEnergy != null)
        {
            playerEnergy.AddEnergy(energyAmount);

            if (clearsWetStatus)
            {
                PlayerStatus status = other.GetComponentInParent<PlayerStatus>();
                if(status != null)
                    status.RemoveWet();
            }

            Collected();
            return;
        }


        if (other.CompareTag("Ground"))
            Destroy(gameObject);
    }
    #endregion
}
