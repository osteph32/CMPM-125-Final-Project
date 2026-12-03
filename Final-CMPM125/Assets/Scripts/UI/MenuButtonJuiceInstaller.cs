using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Adds the shared button feedback to every UI Button in every scene, including
// buttons that live inside inactive panels such as the pause menu. Scenes never
// need to wire this up by hand; they just need a Button.
//
// The profile colors are applied by MenuButtonJuice itself while it wakes, so
// this class only has to make sure the component exists.
public static class MenuButtonJuiceInstaller
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    // Safety net for the very first scene, in case it finished loading before
    // the handler above was attached.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplyToFirstScene()
    {
        ApplyToScene(SceneManager.GetActiveScene());
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyToScene(scene);
    }

    // Returns how many buttons received the component, which makes the behaviour
    // easy to check from tests and the editor.
    public static int ApplyToScene(Scene scene)
    {
        int added = 0;
        GameObject[] roots = scene.GetRootGameObjects();

        for (int i = 0; i < roots.Length; i++)
        {
            // true also walks inactive children, so paused panels are covered.
            Button[] buttons = roots[i].GetComponentsInChildren<Button>(true);

            for (int b = 0; b < buttons.Length; b++)
            {
                if (buttons[b].GetComponent<MenuButtonJuice>() != null)
                    continue;

                buttons[b].gameObject.AddComponent<MenuButtonJuice>();
                added++;
            }
        }

        return added;
    }
}
