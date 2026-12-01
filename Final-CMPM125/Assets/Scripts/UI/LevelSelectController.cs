using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Backs the level select scene. Buttons are found by name so the scene needs no
// persistent OnClick set up by hand.
public class LevelSelectController : MonoBehaviour
{
    [SerializeField] private string mainMenuScene = "Main Menu";

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        WireButton("Level1Button", LoadLevel01);
        WireButton("BackButton", BackToMenu);
    }

    public void LoadLevel01()
    {
        SceneManager.LoadScene("Level01");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
    }

    private static void WireButton(string objectName, UnityEngine.Events.UnityAction action)
    {
        GameObject target = GameObject.Find(objectName);
        if (target == null)
        {
            Debug.LogWarning("LevelSelectController: no button named '" + objectName + "'.");
            return;
        }

        Button button = target.GetComponent<Button>();
        if (button != null)
            button.onClick.AddListener(action);
    }
}
