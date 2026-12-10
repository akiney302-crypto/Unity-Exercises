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
    [SerializeField] private PlayerEnergy _playerEnergy;
    [SerializeField] private PlayerStatus _playerStatus;

    [Header("Flight")]
    [SerializeField, Min(0f)] private float _energyFlyingRate = 20f;
    [SerializeField, Min(0f)] private float _flyForce = 12f;
    [SerializeField, Min(0f)] private float _maxFlySpeed = 5f;

    [Header("Wet Effect")]
    [SerializeField, Min(1f)] private float _wetMassMultiplier = 1.5f;
    #endregion

    #region Properties
    private Rigidbody2D _rb;
    private bool _isGrounded;
    private float _baseMass;

    public bool IsFlying { get; private set; }
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        if (_playerEnergy == null)
            _playerEnergy = GetComponent<PlayerEnergy>();

        if (_playerStatus == null)
            _playerStatus = GetComponent<PlayerStatus>();

        _baseMass = _rb.mass;
    }

    private void OnEnable()
    {
        if (_playerStatus == null)
            return;

        _playerStatus.StunChanged += HandleStunChanged;
        _playerStatus.WetChanged += HandleWetChanged;
        HandleWetChanged(_playerStatus.IsWet);

        if (_playerStatus.IsStunned)
            SetFlying(false);
    }

    private void OnDisable()
    {
        SetFlying(false);
        if (_playerStatus == null)
            return;

        _playerStatus.StunChanged -= HandleStunChanged;
        _playerStatus.WetChanged -= HandleWetChanged;
    }

    private void FixedUpdate()
    {
        if (_isGrounded || (_playerStatus != null && _playerStatus.IsStunned))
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
        bool canFly = requested && !_isGrounded && _playerEnergy != null && _playerEnergy.CurrentEnergy > 0f && (_playerStatus == null || !_playerStatus.IsStunned);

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

        if (_playerEnergy == null || !_playerEnergy.TrySpendEnergy(energyCost))
        {
            SetFlying(false);
            return;
        }

        _rb.AddForce(Vector2.up * _flyForce * _rb.mass, ForceMode2D.Force);

        if (_rb.linearVelocity.y > _maxFlySpeed)
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _maxFlySpeed);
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
        if (_rb == null)
            return;

        _rb.mass = isWet ? _baseMass * _wetMassMultiplier : _baseMass;
    }
    #endregion
}
