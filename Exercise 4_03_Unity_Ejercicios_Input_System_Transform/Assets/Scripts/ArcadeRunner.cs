using UnityEngine;
using UnityEngine.InputSystem;

public class ArcadeRunner : MonoBehaviour
{
    #region Fields
    [Header("Input Actions")]
    [SerializeField] private InputActionReference _move;
    [SerializeField] private InputActionReference _sprint;

    [Header("Movement")]
    [SerializeField] private float _speed = 4f;
    [SerializeField] private float _sprintMultiplier = 1.0f;
    #endregion

    #region Unity Callbacks
    private void OnEnable()
    {
        _move.action.Enable();
        _sprint.action.Enable();
    }

    private void OnDisable()
    {
        _move.action.Disable();
        _sprint.action.Disable();
    }

    private void Update()
    {
        Vector2 input = _move.action.ReadValue<Vector2>();
        if (input.sqrMagnitude > 1f)
            input.Normalize();

        float currentSpeed = _sprint.action.IsPressed()
            ? _speed * _sprintMultiplier
            : _speed;

        Vector3 direction = new Vector3(input.x, 0f, input.y);
        transform.position += direction * currentSpeed * Time.deltaTime;
    }
    #endregion
}
