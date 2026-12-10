using UnityEngine;
using UnityEngine.InputSystem;

public class GeneradorFiguras : MonoBehaviour
{
    #region Fields
    private int _indexActual = 0;
    private int _totalSpawned = 0;
    #endregion

    #region Properties
    public GameObject[] FiguresPrefab;
    public Transform SpawnPoint;
    public float SpawnDistance = 2f;
    #endregion

    #region Unity Callbacks
    private void Start()
    {
        
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            SpawnFigure();
        
    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods
    private void SpawnFigure()
    {
        if (FiguresPrefab == null || FiguresPrefab.Length == 0)
        {
            Debug.LogWarning("No hay figuras asignadas");
            return;
        }

        if(SpawnPoint == null)
        {
            Debug.LogWarning("No hay un punto de spawn asignado");
            return;
        }

        GameObject figure = FiguresPrefab[_indexActual];

        if(figure == null)
        {
            Debug.LogWarning("El elemento está vacío");
            IndexAdvances();
            return;
        }

        Vector3 position = SpawnPoint.position + Vector3.right * (_totalSpawned * SpawnDistance);

        GameObject spawnedFigure = Instantiate(figure, position, SpawnPoint.rotation);

        FiguraInfo figuraInfo = spawnedFigure.GetComponent<FiguraInfo>();
        if(figuraInfo != null)        
            Debug.Log("Figura creada: " + figuraInfo.FigureName);
        else
            Debug.LogWarning("El prefab no tiene FiguraInfo");
        _totalSpawned++;
        IndexAdvances();
    }

    private void IndexAdvances()
    {
        _indexActual++;

        if (_indexActual >= FiguresPrefab.Length)
            _indexActual = 0;
    }
    #endregion
}
