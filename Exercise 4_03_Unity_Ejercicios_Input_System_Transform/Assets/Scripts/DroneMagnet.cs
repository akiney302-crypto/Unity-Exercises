using UnityEngine;
using UnityEngine.InputSystem;

public class DroneMagnet : MonoBehaviour
{
    #region Fields
    [Header("References")]
    [SerializeField] private Camera _sceneCamera;
    [SerializeField] private InputActionReference _moveToCursor;

    [Header("Movement")]
    [SerializeField] private float _moveSpeed = 6f;
    #endregion

    #region Unity Callbacks
    private void OnEnable()
    {
        _moveToCursor.action.Enable();
    }

    private void OnDisable()
    {
        _moveToCursor.action.Disable();
    }

    private void Update()
    {
        if (!_moveToCursor.action.IsPressed())
            return;

        Vector2 mouse = Mouse.current.position.ReadValue();
        Ray ray = _sceneCamera.ScreenPointToRay(mouse);
        Plane ground = new Plane(Vector3.up, Vector3.zero);

        if (ground.Raycast(ray, out float distance))
        {
            Vector3 target = ray.GetPoint(distance);
            transform.position = Vector3.MoveTowards(transform.position, target, _moveSpeed * Time.deltaTime);
        }
    }
    #endregion
}
