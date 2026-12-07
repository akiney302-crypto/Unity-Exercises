using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class MainMenuController : MonoBehaviour
{
    #region Fields
    [Header("Buttons")]
    [SerializeField] private Button _startGameButton; 
    [SerializeField] private Button _exitGameButton; 
    #endregion

    private void OnEnable()
    {
        if(_startGameButton!=null)
            _startGameButton.onClick.AddListener(StartGame);

        if(_exitGameButton!=null)
        _exitGameButton.onClick.AddListener(ExitGame);
    }

    private void OnDisable()
    {
        if(_startGameButton!=null)
            _startGameButton.onClick.RemoveListener(StartGame);

        if(_exitGameButton!=null)
            _exitGameButton.onClick.RemoveListener(ExitGame);
    }

    #region Private Methods

    private void StartGame()
    {
        SceneManager.LoadScene("InGame");
    }

    private void ExitGame()
    {
        Application.Quit();
    }
    #endregion
}
