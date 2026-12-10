using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PersistentCollection : MonoBehaviour
{
    #region Fields
    private readonly List<GameObject> _spawnedObjects = new List<GameObject>();
    private readonly List<int> _savedIds = new List<int>();
    private const string SavedDataKey = "CollectionIds";
    #endregion

    #region Properties
    public List<GameObject> Prefabs = new List<GameObject>();
    public Transform StartPoint;
    public float Spacing = 1.0f;
    #endregion

    #region Unity Callbacks
    private void Start()
    {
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
    }
    #endregion

    #region Private Methods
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
            Debug.LogWarning("No se encontró el prefab.");
            return;
        }

        ElementsCollection data = prefab.GetComponent<ElementsCollection>();

        if (data == null)
        {
            Debug.LogWarning("El prefab no tiene el componente ElementoColeccion.");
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
            Debug.LogWarning("El prefab instanciado no tiene el componente ElementoColeccion.");
            Destroy(newObject);
            return false;
        }

        Debug.Log("Añadido: " + data.Name + " con ID: " + data.Id);
        _spawnedObjects.Add(newObject);
        _savedIds.Add(data.Id);
        return true;
    }

    private void SaveData()
    {
        SavedData savedData = new SavedData();
        savedData.Ids = new List<int>(_savedIds);
        string json = JsonUtility.ToJson(savedData);

        PlayerPrefs.SetString(SavedDataKey, json);
        PlayerPrefs.Save();

        Debug.Log("Colección guardada.");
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

    private void DeleteData()
    {
        PlayerPrefs.DeleteKey(SavedDataKey);
        PlayerPrefs.Save();

        foreach (GameObject spawnedObject in _spawnedObjects)
        {
            if (spawnedObject != null)
                Destroy(spawnedObject);
        }

        _spawnedObjects.Clear();
        _savedIds.Clear();

        Debug.Log("Colección borrada.");
    }
    #endregion
}
