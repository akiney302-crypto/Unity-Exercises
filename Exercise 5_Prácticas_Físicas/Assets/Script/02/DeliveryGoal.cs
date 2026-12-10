using UnityEngine;

public class DeliveryGoal : MonoBehaviour
{
    #region Fields
    private bool _deliveryCompleted = false;
    #endregion

    #region Properties
    public float MinSpeed = 1f;
    public float MaxSpeed = 4f;
    #endregion

    #region Unity Callbacks
    private void OnTriggerEnter(Collider other)
    {
        if (_deliveryCompleted)
            return;

        if(!other.CompareTag("Package"))
            return;

        Rigidbody body = other.attachedRigidbody;

        if (body == null)
        {
            Debug.LogWarning("El paquete no tiene un Rigidbody adjunto.");
            return;
        }

        float arrivedSpeed = body.linearVelocity.magnitude;

    Debug.Log("Velocidad de llegada: " + arrivedSpeed.ToString("F2"));

        if (arrivedSpeed >= MinSpeed && arrivedSpeed <= MaxSpeed)
        {
            _deliveryCompleted = true;
            Debug.Log("Entrega completada con éxito.");
        }
        else
        {
            Debug.Log("Entrega fallida. La velocidad de llegada no está dentro del rango permitido.");
        }
    }
    #endregion
}
