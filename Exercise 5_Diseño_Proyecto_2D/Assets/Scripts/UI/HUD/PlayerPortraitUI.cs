using UnityEngine;
using UnityEngine.UI;

public class PlayerPortraitUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image portraitImage;
    [SerializeField] private PlayerStatus playerStatus;

    [Header("Portraits")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite wetSprite;
    [SerializeField] private Sprite stunnedSprite;

    private void OnEnable()
    {
        if (playerStatus != null)
        {
            playerStatus.StunChanged += HandleStatusChanged;
            playerStatus.WetChanged += HandleStatusChanged;
        }

        RefreshPortrait();
    }

    private void OnDisable()
    {
        if (playerStatus != null)
        {
            playerStatus.StunChanged -= HandleStatusChanged;
            playerStatus.WetChanged -= HandleStatusChanged;
        }
    }


    private void HandleStatusChanged(bool changed)
    {
        RefreshPortrait();
    }

    private void RefreshPortrait()
    {
        if (portraitImage == null)
            return;

        Sprite selectedSprite = normalSprite;

        if (playerStatus == null && playerStatus.IsStunned)
            selectedSprite = stunnedSprite;

        else if (playerStatus == null && playerStatus.IsWet)
            selectedSprite = wetSprite;

        if (selectedSprite != null)
            portraitImage.sprite = selectedSprite;
    }
}
