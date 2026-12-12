using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputSystem : MonoBehaviour
{
    #region Properties
    public event Action OnKeyDamage;
    public event Action OnKeyHeal;
    public event Action OnKeyPoints;
    public event Action OnKeyAddLevel;
    #endregion

    #region Unity Callbacks
    private void Start()
    {
        Debug.Log("Inputs disponibles: D = Quitar vida, H = Curar, P = Añadir puntos, L = Subir nivel");
    }

    private void Update()
    {
        if(Keyboard.current == null) return;

        if(Keyboard.current.dKey.wasPressedThisFrame)
            OnKeyDamage?.Invoke();
        if(Keyboard.current.hKey.wasPressedThisFrame)
            OnKeyHeal?.Invoke();
        if(Keyboard.current.pKey.wasPressedThisFrame)
            OnKeyPoints?.Invoke();
        if(Keyboard.current.lKey.wasPressedThisFrame)
            OnKeyAddLevel?.Invoke();
    }
    #endregion

}
