using System;
using UnityEngine;

public class Points : MonoBehaviour
{
    #region Fields
    [SerializeField] private int _currentPoints = 0;
    [SerializeField] private int _currentLevel = 1;
    #endregion

    #region Properties
    public int CurrentPoints
    {
        get => _currentPoints;
        set
        {
            if (_currentPoints == value)
                return;
            _currentPoints = value;
            OnPointsChanged?.Invoke(_currentPoints);
        }
    }
    public int CurrentLevel
    {
        get => _currentLevel;
        set
        {
            if (_currentLevel == value)
                return;
            _currentLevel = value;
            OnLevelChanged?.Invoke(_currentLevel);
        }
    }

    public event Action<int> OnPointsChanged;
    public event Action<int> OnLevelChanged;
    #endregion

    #region Unity Callbacks
    private void Start()
    {
        
    }
    #endregion

    #region Public Methods
    public void AddPoints(int amount)
    {
        if (amount <= 0)
            return;
        CurrentPoints += amount;
    }

    public void AddLevel()
    {
        CurrentLevel++;
    }
    #endregion
    
}
