using UnityEngine;
using UnityEngine.Serialization;


public class Item : MonoBehaviour, IRecolectable
{   
    #region Enums
    public enum ItemType
    {
        None,
        Pebble,
        Sunray,
        Water
    }
    #endregion

    #region Properties
    [field: SerializeField] public ItemType Type { get; private set; }
    #endregion

    #region Fields
    [Header("Collection Effect")]
    [SerializeField] private GameObject particlesPrefab;

    private bool hasBeenCollected;
    #endregion

    #region Unity Callbacks    
    #endregion

    #region Public Methods    
    public virtual void Collected()
    {
        if (hasBeenCollected)
            return;

        hasBeenCollected = true;

        if (particlesPrefab != null)
            Instantiate(particlesPrefab, transform.position, Quaternion.identity);
            
        Destroy(gameObject);      
    }
    #endregion


}
