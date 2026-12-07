using UnityEngine;


[RequireComponent(typeof(Collider2D))]
public class ItemWater : Item
{
    #region Properties
    [SerializeField, Min(0f)] private float energyPenalty = 10f;
    [SerializeField, Min(0f)] private float wetDuration = 4f;
    #endregion

    #region Unity Callbacks
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Collider2D other = collision.collider;

        if (other.CompareTag("Ground") || other.CompareTag("Platform"))
        {
            Collected();
            return;
        }

        PlayerStatus status = other.GetComponentInParent<PlayerStatus>();
        PlayerEnergy energy = other.GetComponentInParent<PlayerEnergy>();


        if (status == null && energy == null && !other.CompareTag("Player"))
            return;

        if (status != null)
            status.Wet(wetDuration);

        if (energy != null)
                energy.ReduceEnergy(energyPenalty);
        
        Collected();
    }
    #endregion
}
