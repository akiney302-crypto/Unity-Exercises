using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SolarZone : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _rechargePerSecond = 8f;

    private Collider2D _zoneCollider;

    private void Awake()
    {
        _zoneCollider = GetComponent<Collider2D>();
        _zoneCollider.isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerEnergy energy = other.GetComponentInParent<PlayerEnergy>();

        if (energy == null)
            return;

        energy.AddEnergy(_rechargePerSecond * Time.deltaTime);
    }
}
