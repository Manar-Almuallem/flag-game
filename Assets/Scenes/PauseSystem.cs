using UnityEngine;
using static System.Net.Mime.MediaTypeNames;

public class PauseSystem : MonoBehaviour
{
    public GameObject pauseMenuUI;
    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // stop game time
        isPaused = true;
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; // resume game time
        isPaused = false;
    }

    public void QuitGame()
    {
        UnityEngine.Application.Quit();
    }
}
