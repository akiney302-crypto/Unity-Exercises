using System.Collections;
using UnityEngine;

public class DanceTarget : MonoBehaviour
{
    #region Fields
    [Header("Dance Settings")]
    [SerializeField] private int _requiredHits = 3;
    [SerializeField] private float _danceTime = 2f;
    private int _hits;
    #endregion

    #region Public Methods
    public void ReceiveBeat(int power)
    {
        _hits += power;
        Debug.Log($"DanceTarget: {_hits}/{_requiredHits} golpes.");

        if (_hits >= _requiredHits)
        {
            _hits = 0;
            StartCoroutine(Dance());
        }
    }
    #endregion

    #region Private Methods
    private IEnumerator Dance()
    {
        Renderer targetRenderer = GetComponent<Renderer>();
        Color original = targetRenderer != null ? targetRenderer.material.color : Color.white;

        if (targetRenderer != null)
            targetRenderer.material.color = Color.cyan;

        float elapsed = 0f;
        while (elapsed < _danceTime)
        {
            transform.Rotate(0f, 240f * Time.deltaTime, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (targetRenderer != null)
            targetRenderer.material.color = original;
    }
    #endregion
}
