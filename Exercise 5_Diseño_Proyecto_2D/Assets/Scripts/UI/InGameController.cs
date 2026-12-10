using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InGameController : MonoBehaviour
{
    [Header("Pause Menu")]
    [SerializeField] private GameObject _pausePanel;

    public bool IsPaused { get; private set; }

    #region Unity Callbacks
    private void Start()
    {
        if (_pausePanel != null)
            _pausePanel.SetActive(false);

        ResumeGame();
    }

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
            TogglePause();
    }
    #endregion

    public void TogglePause()
    {
        if (IsPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;

        if (_pausePanel != null)
            _pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        if (_pausePanel != null)
            _pausePanel.SetActive(false);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
        IsPaused = false;
    }
}
