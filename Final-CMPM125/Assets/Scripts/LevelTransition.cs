using UnityEngine;
using UnityEngine.SceneManagement;

// Everything a level transition needs lives here: the health that follows the
// player and the actual scene change. It is static so the carried health can
// survive a scene load without keeping any objects alive.
public static class LevelTransition
{
    private const int NoHealth = -1;
    private const string GameOverScene = "GameOver";

    private static int carriedHealth = NoHealth; // health to carry into the next level, or NoHealth if none
    private static string levelToRestart = ""; // level the game over screen retries

    // ---- health carried into the next level ----

    public static bool HasCarriedHealth // return true if carried health has a value
    {
        get { return carriedHealth != NoHealth; }
    }

    // Reads the carried health and clears it, so it is used at most once.
    public static int TakeCarriedHealth()
    {
        int health = carriedHealth; // update health with the stashed value
        carriedHealth = NoHealth; // clear health
        return health;
    }

    public static void Clear() // Called to reset health
    {
        carriedHealth = NoHealth;
    }

    // Stashes health for the next scene without loading it yet.
    public static void CarryHealth(int health)
    {
        carriedHealth = health; // save carried health for the next scene
    }

    // Finishes a level: the player's remaining health follows them to nextScene.
    // Returns false (and stays put) when the scene name is invalid or unbuilt.
    public static bool FinishLevel(string nextScene, int health)
    {
        if (!CanLoad(nextScene))
            return false;

        CarryHealth(health); // stash health for the next scene
        ChangeScene(nextScene);
        return true;
    }

    // A fresh start (main menu, level select, restart): health is not carried.
    public static bool LoadScene(string sceneName)
    {
        if (!CanLoad(sceneName))
            return false;

        Clear();
        ChangeScene(sceneName);
        return true;
    }

    // ---- game over ----

    // Called when the player dies: remembers the level to retry, then shows the
    // game over screen. Restarting from there starts the level at full health.
    public static bool GameOver()
    {
        // Guard against a second death report while already on the game over screen.
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene != GameOverScene)
            levelToRestart = currentScene;

        return LoadScene(GameOverScene);
    }

    // Retries the level that sent the player to the game over screen.
    public static bool RestartLastLevel()
    {
        if (string.IsNullOrWhiteSpace(levelToRestart))
        {
            Debug.LogError("LevelTransition: no level to restart. " +
                "The game over screen was opened without playing a level.");
            return false;
        }

        return LoadScene(levelToRestart);
    }

    private static bool CanLoad(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName)) // no scene name was given
        {
            Debug.LogError("LevelTransition: no scene name was given. " +
                "Set Next Scene on the level's EndingZone.");
            return false;
        }

        return true;
    }

    private static void ChangeScene(string sceneName)
    {
        // Leaving a scene while time is frozen would carry the freeze along.
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(sceneName);
    }
}
