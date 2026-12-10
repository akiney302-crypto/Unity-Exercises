using UnityEngine;

public class BeatSpell : MonoBehaviour
{
    #region Fields
    [Header("Spell")]
    [SerializeField] private DanceTarget _target;
    [SerializeField] private float _cooldown = 1f;
    [SerializeField] private int _power = 1;
    private float _cooldownTimer;
    #endregion

    #region Unity Callbacks
    private void Update()
    {
        _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);
    }
    #endregion

    #region Public Methods
    public bool Cast()
    {
        if (_target == null)
        {
            Debug.LogWarning("BeatSpell: falta asignar Target.");
            return false;
        }

        if (_cooldownTimer > 0f)
        {
            Debug.Log("BeatSpell: en cooldown.");
            return false;
        }

        _target.ReceiveBeat(_power);
        _cooldownTimer = _cooldown;
        return true;
    }
    #endregion
}
