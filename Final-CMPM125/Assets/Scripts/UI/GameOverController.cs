using UnityEngine;
using UnityEngine.UI;

// Backs the game over scene. Buttons are found by name so the scene needs no
// persistent OnClick set up by hand, the same way LevelSelectController works.
public class GameOverController : MonoBehaviour
{
    [SerializeField] private string mainMenuScene = "Main Menu";

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        WireButton("RestartButton", RestartLevel);
        WireButton("MainMenuButton", OpenMainMenu);
    }

    // Retries the level the player died in, at full health.
    public void RestartLevel()
    {
        LevelTransition.RestartLastLevel();
    }

    public void OpenMainMenu()
    {
        LevelTransition.LoadScene(mainMenuScene);
    }

    private static void WireButton(string objectName, UnityEngine.Events.UnityAction action)
    {
        GameObject target = GameObject.Find(objectName);
        if (target == null)
        {
            Debug.LogWarning("GameOverController: no button named '" + objectName + "'.");
            return;
        }

        Button button = target.GetComponent<Button>();
        if (button != null)
            button.onClick.AddListener(action);
    }
}
