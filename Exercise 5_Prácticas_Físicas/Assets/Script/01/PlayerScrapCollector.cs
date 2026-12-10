using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScrapCollector : MonoBehaviour
{
    #region Fields
    [Header("References")]
    [SerializeField] private Rigidbody _playerBody;
    [SerializeField] private Camera _viewCamera;

    [Header("Movement")]
    [SerializeField] private float _moveForce = 18f;
    [SerializeField] private float _maxSpeed = 7f;
    [SerializeField] private float _playerRotationSpeed = 540f;

    [Header("Tractor Beam")]
    [SerializeField] private float _tractorImpulse = 8f;
    [SerializeField] private float _rayDistance = 25f;

    private Vector2 _moveInput;
    #endregion

    #region Unity Callbacks
    private void Update()
    {
        ReadMovementInput();

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            TryTractorScrap();

        if (_playerBody != null)
            Debug.Log("Velocidad del recolector: " + _playerBody.linearVelocity.magnitude.ToString("F2"));
    }

    private void FixedUpdate()
    {
        Vector3 forward = _viewCamera != null ? _viewCamera.transform.forward : transform.forward;
        forward.y = 0f;
        forward.Normalize();

        if (forward.sqrMagnitude < 0.001f)
            forward = transform.forward;

        Vector3 right = Vector3.Cross(Vector3.up, forward);
        Vector3 movement = (right * _moveInput.x + forward * _moveInput.y).normalized;

        if (_playerBody == null)
            return;

        _playerBody.AddForce(movement * _moveForce, ForceMode.Force);

        Vector3 horizontalVelocity = new Vector3(_playerBody.linearVelocity.x, 0f, _playerBody.linearVelocity.z);
        if (horizontalVelocity.magnitude > _maxSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * _maxSpeed;
            _playerBody.linearVelocity = new Vector3(horizontalVelocity.x, _playerBody.linearVelocity.y, horizontalVelocity.z);
        }

        if (_viewCamera != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(forward, Vector3.up);
            Quaternion newRotation = Quaternion.RotateTowards(_playerBody.rotation, targetRotation, _playerRotationSpeed * Time.fixedDeltaTime);
            _playerBody.MoveRotation(newRotation);
        }
    }
    #endregion

    #region Private Methods
    private void ReadMovementInput()
    {
        if (Keyboard.current == null)
        {
            _moveInput = Vector2.zero;
            return;
        }

        float horizontal = Keyboard.current.aKey.isPressed ? -1f : Keyboard.current.dKey.isPressed ? 1f : 0f;
        float vertical = Keyboard.current.wKey.isPressed ? 1f : Keyboard.current.sKey.isPressed ? -1f : 0f;
        _moveInput = new Vector2(horizontal, vertical).normalized;
    }

    private void TryTractorScrap()
    {
        if (_viewCamera == null)
        {
            Debug.LogWarning("No se ha asignado la camara de vista");
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = _viewCamera.ScreenPointToRay(new Vector3(mousePosition.x, mousePosition.y, 0f));

        Debug.DrawRay(ray.origin, ray.direction * _rayDistance, Color.red, 1f);

        if (Physics.Raycast(ray, out RaycastHit hit, _rayDistance))
        {
            Rigidbody targetBody = hit.rigidbody;
            if (hit.collider.CompareTag("Scrap") && targetBody != null)
            {
                Vector3 direction = (transform.position - targetBody.position).normalized;
                targetBody.AddForce(direction * _tractorImpulse, ForceMode.Impulse);
                Debug.Log("Pieza atraida: " + hit.collider.name);
            }
            else
            {
                Debug.Log("El rayo ha impactado: " + hit.collider.name);
            }
        }
        else
        {
            Debug.Log("No se ha detectado ningun objeto");
        }
    }
    #endregion
}
