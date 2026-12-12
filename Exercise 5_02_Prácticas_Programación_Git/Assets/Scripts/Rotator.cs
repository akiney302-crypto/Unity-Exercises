using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float RotationSpeed = 45f;

    private void Update()
    {
        transform.Rotate(Vector3.up, RotationSpeed * Time.deltaTime, Space.World);
    }
}
