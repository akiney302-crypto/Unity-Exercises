using System;
using UnityEngine;

public class PlayerEnergy : MonoBehaviour
{
    public event Action<float, float> EnergyChanged;

    [Header("Energy")]
    [SerializeField, Min(1f)] private float maxEnergy = 100f;
    [SerializeField, Min(0f)] private float startingEnergy = 100f;

    public float CurrentEnergy { get; private set; }
    public float MaxEnergy => maxEnergy;

    private void Awake()
    {
        maxEnergy = Mathf.Max(1f, maxEnergy);
        CurrentEnergy = Mathf.Clamp(startingEnergy, 0f, maxEnergy);
    }

    public bool TrySpendEnergy(float amount)
    {
        if (amount <= 0f)
            return true;

        if (CurrentEnergy < amount)
            return false;

        SetEnergy(CurrentEnergy - amount);
        return true;
    }

    public void AddEnergy(float amount)
    {
        if (amount <= 0f)
            return;

        SetEnergy(CurrentEnergy + amount);
    }

    public void ReduceEnergy(float amount)
    {
        if (amount <= 0f)
            return;

        SetEnergy(CurrentEnergy - amount);
    }

    public void SetEnergy(float value)
    {
        float newValue = Mathf.Clamp(value, 0f, maxEnergy);

        if (Mathf.Approximately(newValue, CurrentEnergy))
            return;

        CurrentEnergy = newValue;
        EnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
    }


}
