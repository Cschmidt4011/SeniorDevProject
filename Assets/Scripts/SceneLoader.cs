using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void FirstLevel()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1);
    }

    // Only works in a build, does nothing in the editor.
    public void QuitGame()
    {
        Application.Quit();
    }
}
