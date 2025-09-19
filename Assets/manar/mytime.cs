using UnityEngine;
using TMPro;                // for TextMeshPro
using UnityEngine.SceneManagement;  // for scene change

public class mytime : MonoBehaviour
{
    public float timeRemaining = 600f; // 600 seconds = 10 minutes
    public TMP_Text timerText;         // drag your TextMeshProUGUI object here in Inspector
    public string sceneToLoad;         // name of the scene to load when timer ends

    private bool timerRunning = true;

    void Update()
    {
        if (timerRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerDisplay(timeRemaining);
            }
            else
            {
                timerRunning = false;
                timeRemaining = 0;
                UpdateTimerDisplay(timeRemaining);

                //  Change scene
                SceneManager.LoadScene(sceneToLoad);
            }
        }
    }

    void UpdateTimerDisplay(float time)
    {
        // Convert seconds minutes:seconds format
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
