using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

// Backs the victory scene shown after the last level. There is only one way
// out: back to the main menu. Buttons are found by name so the scene needs no
// hand-wired OnClick, the same way GameOverController works.
public class VictoryController : MonoBehaviour
{
    [SerializeField] private string mainMenuScene = "Main Menu";

    private bool leaving;

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // The run is over, so nothing should follow the player back out.
        LevelTransition.Clear();

        WireButton("MainMenuButton", OpenMainMenu);
    }

    void Update()
    {
        if (leaving)
            return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        // Escape, Enter or Space all return to the menu.
        if (keyboard.escapeKey.wasPressedThisFrame ||
            keyboard.enterKey.wasPressedThisFrame ||
            keyboard.numpadEnterKey.wasPressedThisFrame ||
            keyboard.spaceKey.wasPressedThisFrame)
        {
            OpenMainMenu();
        }
    }

    public void OpenMainMenu()
    {
        if (leaving)
            return;

        leaving = true;
        LevelTransition.LoadScene(mainMenuScene);
    }

    private static void WireButton(string objectName, UnityEngine.Events.UnityAction action)
    {
        GameObject target = GameObject.Find(objectName);
        if (target == null)
        {
            Debug.LogWarning("VictoryController: no button named '" + objectName + "'.");
            return;
        }

        Button button = target.GetComponent<Button>();
        if (button != null)
            button.onClick.AddListener(action);
    }
}
