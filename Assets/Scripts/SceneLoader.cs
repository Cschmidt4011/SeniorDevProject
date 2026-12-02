using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private const string MainMenuScene = "MainMenu";

    public void FirstLevel()
    {
        SceneManager.LoadScene("SampleScene");
    }

    // Loads the next scene in Build Settings. If this is the last level, goes back to the main menu instead of erroring.
    public void LoadNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            LoadMainMenu();
    }

    // Reloads the current level from scratch (Retry button on the lose screen).
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(MainMenuScene);
    }

    // Only works in a build, does nothing in the editor.
    public void QuitGame()
    {
        Application.Quit();
    }
}
