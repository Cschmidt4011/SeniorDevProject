using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private const string MainMenuScene = "MainMenu";

    // Short wait so the button click sound is heard before the scene is torn down.
    // Realtime, because the pause menu sets timeScale to 0.
    [SerializeField] private float clickDelay = 0.15f;
    private bool loading;

    public void FirstLevel()
    {
        Load(1); // first level = build index 1 (right after MainMenu)
    }

    // Level Select buttons: pass the level number (Level 1 = build index 1, right after MainMenu).
    public void LoadLevel(int level)
    {
        Load(level);
    }

    // Loads the next scene in Build Settings. If this is the last level, goes back to the main menu instead of erroring.
    public void LoadNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            Load(nextIndex);
        else
            LoadMainMenu();
    }

    // Reloads the current level from scratch (Retry button on the lose screen).
    public void RestartLevel()
    {
        Load(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Load(SceneUtility.GetBuildIndexByScenePath("Assets/Scenes/" + MainMenuScene + ".unity"));
    }

    // Only works in a build, does nothing in the editor.
    public void QuitGame()
    {
        StartCoroutine(AfterClick(Application.Quit));
    }

    private void Load(int buildIndex)
    {
        if (loading) return;   // ignore double clicks
        loading = true;
        StartCoroutine(AfterClick(() => SceneManager.LoadScene(buildIndex)));
    }

    private IEnumerator AfterClick(System.Action action)
    {
        yield return new WaitForSecondsRealtime(clickDelay);
        action();
    }
}
