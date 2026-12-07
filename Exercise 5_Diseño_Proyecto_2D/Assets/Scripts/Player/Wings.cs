using System;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerEnergy))]
[RequireComponent(typeof(PlayerStatus))]

public class Wings : MonoBehaviour
{
    public event Action<bool> FlightChanged;

    #region Fields
    [Header("References")]
    [SerializeField] private PlayerEnergy playerEnergy;
    [SerializeField] private PlayerStatus playerStatus;

    [Header("Flight")]
    [SerializeField,Min(0f)] private float _energyFlyingRate = 20f;
    [SerializeField, Min(0f)] private float _flyForce = 12f;
    [SerializeField, Min(0f)] private float _maxFlySpeed = 5f;

    [Header("Wet Effect")]
    [SerializeField, Min(1f)] private float _wetMassMultiplier = 1.5f;
    #endregion

    #region Properties
    private Rigidbody2D rb;
    private bool _isGrounded;
    private float _baseMass;

    public bool IsFlying { get; set; }
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (playerEnergy == null)
            playerEnergy = GetComponent<PlayerEnergy>();

        if (playerStatus == null)
            playerStatus = GetComponent<PlayerStatus>();


        _baseMass = rb.mass;
    }

    private void OnEnable()
    {

        if (playerStatus == null)
            return;

        playerStatus.StunChanged += HandleStunChanged;
        playerStatus.WetChanged += HandleWetChanged;
        HandleWetChanged(playerStatus.IsWet);

        if (playerStatus.IsStunned)
            SetFlying(false);
    }

    private void OnDisable()
    {
        SetFlying(false);
        if (playerStatus == null)
            return;

        playerStatus.StunChanged -= HandleStunChanged;
        playerStatus.WetChanged -= HandleWetChanged;
    }

    private void FixedUpdate()
    {
        if (_isGrounded||(playerStatus!=null&&playerStatus.IsStunned))
        {
            SetFlying(false);
            return;
        }

        if (IsFlying)
            ApplyFlight();
        
    }
    #endregion

    #region Public Methods
    public void SetFlightRequested(bool requested, bool grounded)
    {
        _isGrounded = grounded;
        bool canFly = requested && !_isGrounded && playerEnergy !=null&&playerEnergy.CurrentEnergy>0f && (playerStatus==null||!playerStatus.IsStunned);

        SetFlying(canFly);
    }


    public void StopFlying()
    {
        SetFlying(false);
    }
    #endregion

    #region Private Methods
    private void ApplyFlight()
    {
        float energyCost = _energyFlyingRate * Time.fixedDeltaTime;

        if (playerEnergy == null || !playerEnergy.TrySpendEnergy(energyCost))
        {
            SetFlying(false);
            return;
        }

        rb.AddForce(Vector2.up * _flyForce * rb.mass, ForceMode2D.Force);

        if (rb.linearVelocity.y > _maxFlySpeed)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, _maxFlySpeed);
    }
    private void SetFlying(bool value)
    {
        if (IsFlying == value)
            return;

        IsFlying = value;
        FlightChanged?.Invoke(IsFlying);
    }

    private void HandleStunChanged(bool isStunned)
    {
        if (isStunned)
            SetFlying(false);
    }

    private void HandleWetChanged(bool isWet)
    {
        if (rb == null)
            return;

        rb.mass = isWet ? _baseMass * _wetMassMultiplier : _baseMass;
    }
    #endregion  
}
