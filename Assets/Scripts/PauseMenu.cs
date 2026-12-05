using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject pausePanel; 
    [SerializeField] private GameObject helpMenu;     
    // Win / Lose / Ongoing objects. Whatever was showing comes back on Resume.
    [SerializeField] private GameObject[] gameStateObjects;
    private bool[] wasActive;

    void Start()
    {
        IsPaused = false;
        pausePanel.SetActive(false);
        helpMenu.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (helpMenu.activeSelf) CloseHelp();
        else if (IsPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;

        wasActive = new bool[gameStateObjects.Length];
        for (int i = 0; i < gameStateObjects.Length; i++)
        {
            wasActive[i] = gameStateObjects[i].activeSelf;
            gameStateObjects[i].SetActive(false);
        }
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        helpMenu.SetActive(false);
        pausePanel.SetActive(false);
        for (int i = 0; i < gameStateObjects.Length; i++)
            gameStateObjects[i].SetActive(wasActive[i]);

        Time.timeScale = 1f;
        IsPaused = false;
    }

    public void OpenHelp()
    {
        pausePanel.SetActive(false);
        helpMenu.SetActive(true);
    }

    public void CloseHelp()
    {
        helpMenu.SetActive(false);
        pausePanel.SetActive(true);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        IsPaused = false;
    }
}
