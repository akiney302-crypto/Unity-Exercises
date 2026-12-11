using UnityEngine;
using UnityEngine.InputSystem;

public class GeneradorFiguras : MonoBehaviour
{
    private int _indexActual;
    private int _totalSpawned;
    private GameObject _ultimaFigura;
    private const float VelocidadRotacionInicial = 45f;
    private const float IncrementoVelocidad = 15f;

    public GameObject[] FiguresPrefab;
    public Transform SpawnPoint;
    public float SpawnDistance = 2f;

    private void Start()
    {
        Debug.Log("Generador: Espacio crea; E añade/configura Etiqueta; R añade Rotator; M modifica su velocidad; V alterna Renderer; C elimina Etiqueta.");
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            SpawnFigure();
        if (Keyboard.current.eKey.wasPressedThisFrame)
            AddOrConfigureEtiqueta();
        if (Keyboard.current.rKey.wasPressedThisFrame)
            AddRotator();
        if (Keyboard.current.mKey.wasPressedThisFrame)
            ModifyRotationSpeed();
        if (Keyboard.current.vKey.wasPressedThisFrame)
            ToggleRenderers();
        if (Keyboard.current.cKey.wasPressedThisFrame)
            RemoveEtiqueta();
    }

    private void SpawnFigure()
    {
        if (FiguresPrefab == null || FiguresPrefab.Length == 0)
        {
            Debug.LogWarning("No hay figuras asignadas.");
            return;
        }

        if (SpawnPoint == null)
        {
            Debug.LogWarning("No hay un punto de spawn asignado.");
            return;
        }

        if (_indexActual >= FiguresPrefab.Length)
            _indexActual = 0;

        GameObject prefab = FiguresPrefab[_indexActual];
        if (prefab == null)
        {
            Debug.LogWarning("El elemento del índice actual está vacío.");
            AdvanceIndex();
            return;
        }

        Vector3 position = SpawnPoint.position + Vector3.right * (_totalSpawned * SpawnDistance);
        _ultimaFigura = Instantiate(prefab, position, SpawnPoint.rotation);

        FiguraInfo info = _ultimaFigura.GetComponent<FiguraInfo>();
        if (info != null)
            Debug.Log("Figura creada: " + info.FigureName);
        else
            Debug.LogWarning("El prefab no tiene FiguraInfo.");

        _totalSpawned++;
        AddOrConfigureEtiqueta();
        AdvanceIndex();
    }

    private void AddOrConfigureEtiqueta()
    {
        if (!TryGetLastFigure(out GameObject figure))
            return;

        EtiquetaRuntime etiqueta = figure.GetComponent<EtiquetaRuntime>();
        if (etiqueta == null)
            etiqueta = figure.AddComponent<EtiquetaRuntime>();

        string nombre = figure.GetComponent<FiguraInfo>()?.FigureName ?? figure.name;
        etiqueta.Configurar("Figura " + nombre + " #" + _totalSpawned);
        Debug.Log("Etiqueta configurada: " + etiqueta.Texto);
    }

    private void AddRotator()
    {
        if (!TryGetLastFigure(out GameObject figure))
            return;

        Rotator rotator = figure.GetComponent<Rotator>();
        if (rotator == null)
            rotator = figure.AddComponent<Rotator>();
        rotator.RotationSpeed = VelocidadRotacionInicial;
        Debug.Log("Rotator añadido/configurado: " + rotator.RotationSpeed + " grados/s.");
    }

    private void ModifyRotationSpeed()
    {
        if (!TryGetLastFigure(out GameObject figure))
            return;

        Rotator rotator = figure.GetComponent<Rotator>();
        if (rotator == null)
        {
            Debug.Log("La última figura no tiene Rotator. Pulsa R para añadirlo.");
            return;
        }

        rotator.RotationSpeed += IncrementoVelocidad;
        Debug.Log("Velocidad de rotación: " + rotator.RotationSpeed + " grados/s.");
    }

    private void ToggleRenderers()
    {
        if (!TryGetLastFigure(out GameObject figure))
            return;

        Renderer[] renderers = figure.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            Debug.LogWarning("La figura no tiene Renderer en su jerarquía.");
            return;
        }

        bool activar = !renderers[0].enabled;
        foreach (Renderer item in renderers)
            item.enabled = activar;
        Debug.Log("Renderers " + (activar ? "activados." : "desactivados."));
    }

    private void RemoveEtiqueta()
    {
        if (!TryGetLastFigure(out GameObject figure))
            return;

        EtiquetaRuntime etiqueta = figure.GetComponent<EtiquetaRuntime>();
        if (etiqueta == null)
        {
            Debug.Log("La última figura no tiene EtiquetaRuntime.");
            return;
        }

        Destroy(etiqueta);
        Debug.Log("EtiquetaRuntime eliminado; la figura y FiguraInfo siguen activos.");
    }

    private bool TryGetLastFigure(out GameObject figure)
    {
        figure = _ultimaFigura;
        if (figure != null)
            return true;

        Debug.LogWarning("Primero crea una figura con Espacio.");
        return false;
    }

    private void AdvanceIndex()
    {
        _indexActual++;
        if (FiguresPrefab != null && _indexActual >= FiguresPrefab.Length)
            _indexActual = 0;
    }
}
