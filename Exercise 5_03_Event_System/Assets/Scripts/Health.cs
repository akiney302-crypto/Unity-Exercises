using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    #region Fields
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _currentHealth = 100;
    #endregion

    #region Properties
    public int CurrentHealth
    {
        get => _currentHealth;
        set
        {
            int clampedValue = Mathf.Clamp(value, 0, _maxHealth);

            if (_currentHealth == clampedValue)
                return;

            _currentHealth = clampedValue;
            OnHealthChanged?.Invoke(_currentHealth);
        }
    }
    public event Action<int> OnHealthChanged;
    #endregion


    #region Public Methods
    public void TakeDamage(int amount)
    {
        if (amount <= 0)
            return;

        CurrentHealth -= amount;
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
            return;

        CurrentHealth += amount;
    }

    #endregion
}
