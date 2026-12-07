using UnityEngine;


[RequireComponent(typeof(Collider2D))]
public class SolarZone : MonoBehaviour
{
    [SerializeField, Min(0f)] private float rechargePerSecond = 8f;

    private Collider2D zoneCollider;

    private void Awake()
    {
        zoneCollider = GetComponent<Collider2D>();
        zoneCollider.isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerEnergy energy = other.GetComponentInParent<PlayerEnergy>();

        if (energy == null)
            return;

        energy.AddEnergy(rechargePerSecond * Time.deltaTime);
    }
}
