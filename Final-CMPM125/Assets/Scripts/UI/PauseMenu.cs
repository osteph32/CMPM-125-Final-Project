using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ESC opens the PausedPanel that lives under the level's UI canvas.
// While paused, time and audio stop and the cursor is freed for the buttons.
public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject pausedPanel;
    [SerializeField] private string levelSelectScene = "LevelSelect";
    [SerializeField] private string mainMenuScene = "Main Menu";

    private Button restartButton;
    private Button levelSelectButton;
    private Button mainMenuButton;

    void Awake()
    {
        // A previous pause must never leak into a fresh scene.
        Time.timeScale = 1f;
        AudioListener.pause = false;
        IsPaused = false;

        if (pausedPanel == null)
            pausedPanel = FindPausedPanel();

        if (pausedPanel == null)
        {
            Debug.LogWarning("PauseMenu: no GameObject named 'PausedPanel' in this scene.");
            return;
        }

        pausedPanel.SetActive(false);

        restartButton = FindButton("RestartButton");
        levelSelectButton = FindButton("Levelselectionbutton");
        mainMenuButton = FindButton("MainMenuButton");

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartLevel);
        if (levelSelectButton != null)
            levelSelectButton.onClick.AddListener(OpenLevelSelect);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(OpenMainMenu);
    }

    void OnDisable()
    {
        // Leaving the scene (or the object) while paused would keep time frozen.
        if (IsPaused)
            Resume();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            TogglePause();
    }

    public void TogglePause()
    {
        if (pausedPanel == null)
            return;

        if (IsPaused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        if (pausedPanel == null || IsPaused)
            return;

        IsPaused = true;
        pausedPanel.SetActive(true);

        Time.timeScale = 0f;
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (EventSystem.current != null && restartButton != null)
            EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
    }

    public void Resume()
    {
        IsPaused = false;

        if (pausedPanel != null)
            pausedPanel.SetActive(false);

        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    public void RestartLevel()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OpenLevelSelect()
    {
        LoadScene(levelSelectScene);
    }

    public void OpenMainMenu()
    {
        LoadScene(mainMenuScene);
    }

    private void LoadScene(string sceneName)
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(sceneName);
    }

    private Button FindButton(string objectName)
    {
        foreach (Button button in pausedPanel.GetComponentsInChildren<Button>(true))
        {
            if (button.gameObject.name == objectName)
                return button;
        }

        return null;
    }

    private static GameObject FindPausedPanel()
    {
        // GameObject.Find skips inactive objects, and the panel is inactive by default.
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "PausedPanel")
                    return child.gameObject;
            }
        }

        return null;
    }
}
