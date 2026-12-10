using UnityEngine;
using UnityEngine.InputSystem;

public class CameraOrbitFollow : MonoBehaviour
{
    #region Fields
    [Header("Target")]
    [SerializeField] private Transform _target;

    [Header("Orbit")]
    [SerializeField] private Vector3 _targetOffset = new Vector3(0f, 1f, 0f);
    [SerializeField] private float _sensitivity = 0.2f;

    [Header("Pitch Limits")]
    [SerializeField] private float _minPitch = -20f;
    [SerializeField] private float _maxPitch = 75f;

    [Header("Follow")]
    [SerializeField] private float _followSmoothTime = 0.08f;

    private float _yaw;
    private float _pitch;
    private float _distance;
    private Vector3 _followVelocity;
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        if (_target == null)
        {
            Debug.LogWarning("No se ha asignado el recolector como objetivo de la cámara.", this);
            return;
        }

        Vector3 focusPoint = _target.position + _targetOffset;
        Vector3 offset = transform.position - focusPoint;
        _distance = Mathf.Max(offset.magnitude, 0.1f);
        Vector3 direction = offset.normalized;
        _yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        _pitch = Mathf.Asin(direction.y) * Mathf.Rad2Deg;
        _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);
    }

    private void LateUpdate()
    {
        if (_target == null)
            return;

        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            _yaw += mouseDelta.x * _sensitivity;
            _pitch = Mathf.Clamp(_pitch - mouseDelta.y * _sensitivity, _minPitch, _maxPitch);
        }

        float pitchRadians = _pitch * Mathf.Deg2Rad;
        float yawRadians = _yaw * Mathf.Deg2Rad;
        Vector3 orbitOffset = new Vector3(
            Mathf.Sin(yawRadians) * Mathf.Cos(pitchRadians),
            Mathf.Sin(pitchRadians),
            Mathf.Cos(yawRadians) * Mathf.Cos(pitchRadians)) * _distance;

        Vector3 focus = _target.position + _targetOffset;
        Vector3 desiredPosition = focus + orbitOffset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _followVelocity, _followSmoothTime);
        transform.LookAt(focus);
    }
    #endregion
}
