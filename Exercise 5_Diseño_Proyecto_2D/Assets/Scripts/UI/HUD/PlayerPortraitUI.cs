using UnityEngine;
using UnityEngine.UI;

public class PlayerPortraitUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image _portraitImage;
    [SerializeField] private PlayerStatus _playerStatus;

    [Header("Portraits")]
    [SerializeField] private Sprite _normalSprite;
    [SerializeField] private Sprite _wetSprite;
    [SerializeField] private Sprite _stunnedSprite;

    private void OnEnable()
    {
        if (_playerStatus != null)
        {
            _playerStatus.StunChanged += HandleStatusChanged;
            _playerStatus.WetChanged += HandleStatusChanged;
        }

        RefreshPortrait();
    }

    private void OnDisable()
    {
        if (_playerStatus != null)
        {
            _playerStatus.StunChanged -= HandleStatusChanged;
            _playerStatus.WetChanged -= HandleStatusChanged;
        }
    }

    private void HandleStatusChanged(bool changed)
    {
        RefreshPortrait();
    }

    private void RefreshPortrait()
    {
        if (_portraitImage == null)
            return;

        Sprite selectedSprite = _normalSprite;

        if (_playerStatus == null && _playerStatus.IsStunned)
            selectedSprite = _stunnedSprite;
        else if (_playerStatus == null && _playerStatus.IsWet)
            selectedSprite = _wetSprite;

        if (selectedSprite != null)
            _portraitImage.sprite = selectedSprite;
    }
}
