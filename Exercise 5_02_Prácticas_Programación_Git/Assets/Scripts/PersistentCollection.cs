using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PersistentCollection : MonoBehaviour
{
    private readonly List<GameObject> _spawnedObjects = new List<GameObject>();
    private const string SavedDataKey = "CollectionIds";
    private const float VelocidadRotacionInicial = 45f;
    private const float IncrementoVelocidad = 15f;

    public List<GameObject> Prefabs = new List<GameObject>();
    public Transform StartPoint;
    public float Spacing = 1.0f;

    private void Start()
    {
        Debug.Log("Colección: A añade; G guarda; X borra; I inspecciona componentes; B añade auxiliares; M modifica Rotator; V alterna Renderer; C elimina Etiqueta.");
        LoadSavedData();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.aKey.wasPressedThisFrame)
            SpawnObject();
        if (Keyboard.current.gKey.wasPressedThisFrame)
            SaveData();
        if (Keyboard.current.xKey.wasPressedThisFrame)
            DeleteData();
        if (Keyboard.current.iKey.wasPressedThisFrame)
            InspectLastObject();
        if (Keyboard.current.bKey.wasPressedThisFrame)
            AddOrConfigureComponents();
        if (Keyboard.current.mKey.wasPressedThisFrame)
            ModifyRotationSpeed();
        if (Keyboard.current.vKey.wasPressedThisFrame)
            ToggleRenderers();
        if (Keyboard.current.cKey.wasPressedThisFrame)
            RemoveEtiqueta();
    }

    private void SpawnObject()
    {
        if (Prefabs == null || Prefabs.Count == 0)
        {
            Debug.LogWarning("No hay prefabs asignados.");
            return;
        }

        int index = _spawnedObjects.Count % Prefabs.Count;
        GameObject prefab = Prefabs[index];
        if (prefab == null)
        {
            Debug.LogWarning("El prefab seleccionado está vacío.");
            return;
        }

        CreateInstance(prefab);
    }

    private bool CreateElementById(int id)
    {
        if (Prefabs == null)
            return false;

        foreach (GameObject prefab in Prefabs)
        {
            if (prefab == null)
                continue;

            ElementsCollection data = prefab.GetComponent<ElementsCollection>();
            if (data != null && data.Id == id)
                return CreateInstance(prefab);
        }

        Debug.LogWarning("No existe un prefab con el ID: " + id);
        return false;
    }

    private bool CreateInstance(GameObject prefab)
    {
        if (StartPoint == null)
        {
            Debug.LogWarning("Falta asignar el punto inicial.");
            return false;
        }

        Vector3 position = StartPoint.position + Vector3.right * (_spawnedObjects.Count * Spacing);
        GameObject newObject = Instantiate(prefab, position, Quaternion.identity);
        ElementsCollection data = newObject.GetComponent<ElementsCollection>();
        if (data == null)
        {
            Debug.LogWarning("El prefab instanciado no tiene ElementsCollection; se elimina la instancia incompleta.");
            Destroy(newObject);
            return false;
        }

        _spawnedObjects.Add(newObject);
        Debug.Log("Añadido: " + data.Name + " con ID: " + data.Id);
        return true;
    }

    private void SaveData()
    {
        SavedData savedData = new SavedData();
        foreach (GameObject item in _spawnedObjects)
        {
            if (item == null)
                continue;

            ElementsCollection data = item.GetComponent<ElementsCollection>();
            if (data != null)
                savedData.Ids.Add(data.Id);
        }

        string json = JsonUtility.ToJson(savedData);
        PlayerPrefs.SetString(SavedDataKey, json);
        PlayerPrefs.Save();
        Debug.Log("Colección guardada: " + savedData.Ids.Count + " elementos.");
    }

    private void LoadSavedData()
    {
        if (!PlayerPrefs.HasKey(SavedDataKey))
        {
            Debug.Log("No hay datos guardados.");
            return;
        }

        string json = PlayerPrefs.GetString(SavedDataKey);
        if (string.IsNullOrEmpty(json))
        {
            Debug.LogWarning("Los datos guardados están vacíos.");
            return;
        }

        SavedData savedData = JsonUtility.FromJson<SavedData>(json);
        if (savedData == null || savedData.Ids == null)
        {
            Debug.LogWarning("Error al cargar los datos guardados.");
            return;
        }

        foreach (int id in savedData.Ids)
            CreateElementById(id);

        Debug.Log("Colección cargada.");
    }

    private void InspectLastObject()
    {
        if (!TryGetLastObject(out GameObject item))
            return;

        Behaviour[] components = item.GetComponents<Behaviour>();
        Debug.Log(item.name + " tiene " + components.Length + " componentes Behaviour en este objeto.");
        foreach (Behaviour component in components)
            Debug.Log("Componente: " + component.GetType().Name + " (" + (component.enabled ? "activo" : "inactivo") + ")");

        Renderer[] renderers = item.GetComponentsInChildren<Renderer>(true);
        Debug.Log("Renderers encontrados en el objeto y sus hijos: " + renderers.Length + ".");
    }

    private void AddOrConfigureComponents()
    {
        if (!TryGetLastObject(out GameObject item))
            return;

        EtiquetaRuntime etiqueta = item.GetComponent<EtiquetaRuntime>();
        if (etiqueta == null)
            etiqueta = item.AddComponent<EtiquetaRuntime>();
        ElementsCollection data = item.GetComponent<ElementsCollection>();
        etiqueta.Configurar("Colección: " + (data != null ? data.Name : item.name));

        Rotator rotator = item.GetComponent<Rotator>();
        if (rotator == null)
            rotator = item.AddComponent<Rotator>();
        rotator.RotationSpeed = VelocidadRotacionInicial;
        Debug.Log("Etiqueta y Rotator añadidos/configurados en " + item.name + ".");
    }

    private void ModifyRotationSpeed()
    {
        if (!TryGetLastObject(out GameObject item))
            return;

        Rotator rotator = item.GetComponent<Rotator>();
        if (rotator == null)
        {
            Debug.Log("El último elemento no tiene Rotator. Pulsa B para añadirlo.");
            return;
        }

        rotator.RotationSpeed += IncrementoVelocidad;
        Debug.Log("Velocidad de rotación: " + rotator.RotationSpeed + " grados/s.");
    }

    private void ToggleRenderers()
    {
        if (!TryGetLastObject(out GameObject item))
            return;

        Renderer[] renderers = item.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            Debug.LogWarning("El elemento no tiene Renderer en su jerarquía.");
            return;
        }

        bool activar = !renderers[0].enabled;
        foreach (Renderer renderer in renderers)
            renderer.enabled = activar;
        Debug.Log("Renderers " + (activar ? "activados." : "desactivados."));
    }

    private void RemoveEtiqueta()
    {
        if (!TryGetLastObject(out GameObject item))
            return;

        EtiquetaRuntime etiqueta = item.GetComponent<EtiquetaRuntime>();
        if (etiqueta == null)
        {
            Debug.Log("El último elemento no tiene EtiquetaRuntime.");
            return;
        }

        Destroy(etiqueta);
        Debug.Log("EtiquetaRuntime eliminado; ElementsCollection y el objeto se conservan.");
    }

    private bool TryGetLastObject(out GameObject item)
    {
        for (int i = _spawnedObjects.Count - 1; i >= 0; i--)
        {
            if (_spawnedObjects[i] == null)
            {
                _spawnedObjects.RemoveAt(i);
                continue;
            }

            item = _spawnedObjects[i];
            return true;
        }

        item = null;
        Debug.LogWarning("Primero añade o carga un elemento.");
        return false;
    }

    private void DeleteData()
    {
        PlayerPrefs.DeleteKey(SavedDataKey);
        PlayerPrefs.Save();

        foreach (GameObject item in _spawnedObjects)
        {
            if (item != null)
                Destroy(item);
        }

        _spawnedObjects.Clear();
        Debug.Log("Colección borrada.");
    }
}
