using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    #region Fields
    [SerializeField] private Health _health;
    [SerializeField] private Points _points;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private TMP_Text _pointsText;
    [SerializeField] private TMP_Text _levelText;
    #endregion    

    #region Unity Callbacks
    private void OnEnable()
    {
        if (_health != null)
            _health.OnHealthChanged += UpdateHealth;

        if (_points != null)
        {
            _points.OnPointsChanged += UpdatePoints;
            _points.OnLevelChanged += UpdateLevel;
        }

    }

    private void Start()
    {
        if (_health != null)
            UpdateHealth(_health.CurrentHealth);

        if (_points != null)
        {
            UpdatePoints(_points.CurrentPoints);
            UpdateLevel(_points.CurrentLevel);
        }
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnHealthChanged -= UpdateHealth;

        if (_points != null)
        {
            _points.OnPointsChanged -= UpdatePoints;
            _points.OnLevelChanged -= UpdateLevel;
        }

    }
    #endregion

    #region Public Methods
    public void UpdateHealth(int value)
    {
        if (_healthText != null)
            _healthText.text = $"Health: {value}";

        if (_healthSlider != null)
            _healthSlider.value = value;
    }

    public void UpdatePoints(int value)
    {
        if (_pointsText != null)
            _pointsText.text = $"Points: {value}";
    }

    public void UpdateLevel(int value)
    {
        if (_levelText != null)
            _levelText.text = $"Level: {value}";
    }
    #endregion

}
