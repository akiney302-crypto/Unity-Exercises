using UnityEngine;
using UnityEngine.InputSystem;

public class GhostDJ : MonoBehaviour
{
    #region Fields
    [Header("Beat")]
    [SerializeField] private BeatSpell _selectedBeat;

    [Header("Energy")]
    [SerializeField] private float _energy = 30f;
    private int _combo;
    #endregion

    #region Unity Callbacks
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            PerformBeat();
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 380, 25), $"ESPACIO = lanzar beat | Energia: {_energy:0} | Combo: {_combo}");
    }
    #endregion

    #region Public Methods
    public void PerformBeat()
    {
        if (_selectedBeat == null)
        {
            Debug.LogWarning("GhostDJ: falta asignar Selected Beart.");
            return;
        }

        if (_energy < 10f)
        {
            Debug.Log("GhostDJ: no hay energia suficiente");
            return;
        }

        if (_selectedBeat.Cast())
        {
            _energy -= 10f;
            _combo++;
            Debug.Log($"Beat lanzado. Combo: {_combo} | Energia: {_energy}");
        }
    }
    #endregion
}
