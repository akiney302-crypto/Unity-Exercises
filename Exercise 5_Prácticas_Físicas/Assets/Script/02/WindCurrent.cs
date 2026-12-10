using UnityEngine;

public class WindCurrent : MonoBehaviour
{
    #region Fields
    private Rigidbody _objectInZone;
    #endregion

    #region Properties
    public float WindForce = 120f;
    [SerializeField] private float _directionVariation = 5f;
    [SerializeField] private float _variationSpeed = 1f;
    #endregion

    private float _variationOffset;

    #region Unity Callbacks
    private void Awake()
    {
        _variationOffset = Random.Range(0f, 2f * Mathf.PI);
    }

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody body =other.attachedRigidbody;

        if(body!=null)
        {
            _objectInZone = body;
            Debug.Log("Objeto dentro de la corriente: " + body.name);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;

        if(body!=null && body == _objectInZone)
        {
            _objectInZone = null;
            Debug.Log("Objeto fuera de la corriente");
        }
    }

    private void FixedUpdate()
    {
        if (_objectInZone != null)
        {
            float angle = Mathf.Sin(Time.time * _variationSpeed + _variationOffset) * _directionVariation;
            Vector3 direction = Quaternion.AngleAxis(angle, transform.forward) * transform.up;
            _objectInZone.AddForce(direction * WindForce, ForceMode.Force);
        }
    }
    #endregion

}
