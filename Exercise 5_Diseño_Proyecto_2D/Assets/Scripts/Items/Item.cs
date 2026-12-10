using UnityEngine;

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
    [SerializeField] private GameObject _particlesPrefab;

    private bool _hasBeenCollected;
    #endregion

    #region Public Methods
    public virtual void Collected()
    {
        if (_hasBeenCollected)
            return;

        _hasBeenCollected = true;

        if (_particlesPrefab != null)
            Instantiate(_particlesPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
    #endregion
}
