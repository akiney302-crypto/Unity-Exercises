using UnityEngine;

public class CursorManager : MonoBehaviour
{
    [Header("Cursor")]
    [SerializeField] private Texture2D _cursorTexture;
    [SerializeField] private Vector2 _hotSpot = Vector2.zero;
    [SerializeField] private CursorMode _cursorMode = CursorMode.Auto;

    private void Awake()
    {
        ApplyCursor();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            ApplyCursor();
    }

    private void ApplyCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (_cursorTexture == null)
        {
            Cursor.SetCursor(null, Vector2.zero, _cursorMode);
            return;
        }

        Cursor.SetCursor(_cursorTexture, _hotSpot, _cursorMode);
    }

    public void UseDefaultCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, _cursorMode);
    }
}
