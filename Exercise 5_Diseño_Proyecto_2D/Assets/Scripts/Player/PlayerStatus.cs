using System;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    public event Action<bool> StunChanged;
    public event Action<bool> WetChanged;

    public bool IsStunned { get; private set; }
    public bool IsWet { get; private set; }

    public float MovMultiplier => IsWet ? 0.5f : 1f;

    public void Stun(float duration)
    {
        CancelInvoke(nameof(RecoverFromStun));

        if (duration <= 0f)
        {
            SetStunned(false);
            return;
        }

        SetStunned(true);
            Invoke(nameof(RecoverFromStun), duration);        
    }

    public void RecoverFromStun()
    {
        CancelInvoke(nameof(RecoverFromStun));
        SetStunned(false);
    }

    public void Wet(float duration)
    {
        CancelInvoke(nameof(RemoveWet));
        if (duration <= 0f)
        {
            SetWet(false);
            return;
        }
        SetWet(true);
            Invoke(nameof(RemoveWet), duration);
    }

    public void RemoveWet()
    {
        CancelInvoke(nameof(RemoveWet));
        SetWet(false);
    }

    private void SetStunned(bool value)
    {
        if (IsStunned == value)
            return;

        IsStunned = value;
        StunChanged?.Invoke(IsStunned);
    }

    private void SetWet(bool value)
    {
        if (IsWet == value)
            return;

        IsWet = value;
        WetChanged?.Invoke(IsWet);
    }

    private void OnDisable()
    {
        CancelInvoke();
        SetStunned(false);
        SetWet(false);
    }
}
