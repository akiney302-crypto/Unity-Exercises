using UnityEngine;

public class ScrapRecycler : MonoBehaviour
{
    #region Fields
    private int _collectedCount;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Scrap"))
            return;

        _collectedCount++;
        Debug.Log("Piezas recolectadas: " + _collectedCount);
        Destroy(other.gameObject);
    }
    #endregion
}
