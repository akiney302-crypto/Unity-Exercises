using UnityEngine;

public class PlanetRotation : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private float _rotationPeriodHours = 24f;
    [SerializeField] private float _simulatedHoursPerSecond = 24f;

    private void Update()
    {
        if (Mathf.Approximately(_rotationPeriodHours, 0f))
            return;

        float degreesPerHour = 360f / Mathf.Abs(_rotationPeriodHours);
        float degrees = degreesPerHour * _simulatedHoursPerSecond * Time.deltaTime;
        transform.Rotate(Vector3.up, degrees, Space.Self);
    }
}
