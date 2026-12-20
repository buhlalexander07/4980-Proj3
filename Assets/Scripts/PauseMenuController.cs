using UnityEngine;
using UnityEngine.InputSystem;

// Manages the player's pause menu independently of
// knockout and end-of-day gameplay suspension.
[DefaultExecutionOrder(-100)]
public class PauseMenuController : MonoBehaviour
{
    [Header("Menu References")]
    [SerializeField] private GameObject menuRoot;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject quitButton;

    private bool isPaused;
    private bool resumeRequested;
    private float previousTimeScale;

    void Awake()
    {
        // Browsers do not allow Unity to close the hosting tab.
#if UNITY_WEBGL
    quitButton.SetActive(false);
#endif

        menuRoot.SetActive(false);
    }

    void Update()
    {
        var keyboard = Keyboard.current;

        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
        {
            return;
        }

        if (isPaused)
        {
            if (controlsPanel.activeSelf)
            {
                ShowPauseMenu();
            }
            else
            {
                Resume();
            }
        }
        else if (Time.timeScale > 0f)
        {
            Pause();
        }
    }

    void LateUpdate()
    {
        if (!resumeRequested)
        {
            return;
        }

        resumeRequested = false;
        isPaused = false;

        menuRoot.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = previousTimeScale;
    }

    /// <summary>
    /// Suspends gameplay and opens the pause menu.
    /// </summary>
    private void Pause()
    {
        previousTimeScale = Time.timeScale;
        isPaused = true;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        menuRoot.SetActive(true);
        ShowPauseMenu();
    }

    /// <summary>
    /// Requests that gameplay resume after this frame's input processing.
    /// </summary>
    public void Resume()
    {
        if (!isPaused)
        {
            return;
        }

        resumeRequested = true;
    }

    /// <summary>
    /// Displays the existing controls guide without resuming gameplay.
    /// </summary>
    public void ShowControls()
    {
        pauseMenuPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    /// <summary>
    /// Returns from the controls guide to the pause menu.
    /// </summary>
    public void ShowPauseMenu()
    {
        controlsPanel.SetActive(false);
        pauseMenuPanel.SetActive(true);
    }

    /// <summary>
    /// Closes the standalone game application.
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
    }
}
