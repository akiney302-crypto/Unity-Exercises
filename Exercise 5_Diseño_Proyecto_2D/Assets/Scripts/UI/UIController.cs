using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class UIController : MonoBehaviour
{
    #region Fields
    [Header("Player References")]
    [SerializeField] private PlayerEnergy _playerEnergy;
    [SerializeField] private Transform _playerTransform;

    [Header("HUD References")]
    [SerializeField] private Slider _energySlider;
    [SerializeField] private TextMeshProUGUI _energyText;
    [SerializeField] private TextMeshProUGUI _altitudeText;
    #endregion

    #region Properties
    private int lastDisplayedAltitude = int.MinValue;
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        if (_playerTransform == null && _playerEnergy != null)
            _playerTransform = _playerEnergy.transform;
    }

    private void OnEnable()
    {
        if (_playerEnergy == null)
            return;

        _playerEnergy.EnergyChanged += RefreshEnergy;
        RefreshEnergy(_playerEnergy.CurrentEnergy, _playerEnergy.MaxEnergy);
    }

    private void OnDisable()
    {
        if (_playerEnergy != null)
            _playerEnergy.EnergyChanged -= RefreshEnergy;
    }

    private void Update()
    {
        UpdateAltitude();
    }

    private void RefreshEnergy(float currentEnergy, float maximumEnergy)
    {
        if (_energySlider != null)
        {
            _energySlider.minValue = 0f;
            _energySlider.maxValue = maximumEnergy;
            _energySlider.SetValueWithoutNotify(currentEnergy);
        }

        if (_energyText != null)
            _energyText.text = $"{Mathf.CeilToInt(currentEnergy)}/{Mathf.CeilToInt(maximumEnergy)}";
    }

    private void UpdateAltitude()
    {
        if (_playerTransform == null || _altitudeText == null)
            return;

        int currentAltitude = Mathf.FloorToInt(_playerTransform.position.y);

        if (currentAltitude == lastDisplayedAltitude)
            return;
        lastDisplayedAltitude = currentAltitude;
        _altitudeText.text = $"Altura: {currentAltitude}";
    }
    #endregion
}
