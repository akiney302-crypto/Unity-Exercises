using UnityEngine;

public class EventSystem : MonoBehaviour
{
    #region Fields
    [SerializeField] private InputSystem _inputs;
    [SerializeField] private Health _health;
    [SerializeField] private Points _points;
    #endregion

    #region Properties
    #endregion

    #region Unity Callbacks
    private void OnEnable()
    {
        if (_inputs == null) return;
        _inputs.OnKeyDamage += HandleDamage;
        _inputs.OnKeyHeal += HandleHeal;
        _inputs.OnKeyPoints += HandlePoints;
        _inputs.OnKeyAddLevel += HandleAddLevel;
    }
    private void OnDisable()
    {
        if (_inputs == null) return;
        _inputs.OnKeyDamage -= HandleDamage;
        _inputs.OnKeyHeal -= HandleHeal;
        _inputs.OnKeyPoints -= HandlePoints;
        _inputs.OnKeyAddLevel -= HandleAddLevel;
    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods
    private void HandleDamage()
    {
        if (_health == null) return;
        _health.TakeDamage(10);
    }
    private void HandleHeal()
    {
        if (_health == null) return;
        _health.Heal(10);
    }
    private void HandlePoints()
    {
        if (_points == null) return;
        _points.AddPoints(10);
    }
    private void HandleAddLevel()
    {
        if (_points == null) return;
        _points.AddLevel();
    }

    #endregion
}
