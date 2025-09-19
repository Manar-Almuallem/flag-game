using UnityEngine;
using UnityEngine.UI;  // For UI Text
using UnityEngine.SceneManagement;

public class GlobalTimer : MonoBehaviour
{
    public static GlobalTimer Instance;  // Singleton
    public UnityEngine.UI.Text timerText;               // Reference to UI Text (or use TMP if you prefer)
    public float totalTime = 360f;       // Example: 6 minutes (in seconds)

    private float timeRemaining;
    private bool timerRunning = true;

    void Awake()
    {
        // Singleton pattern to keep only one timer across scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);  // Keep object when changing scenes
            timeRemaining = totalTime;     // Start with full time
        }
        else
        {
            Destroy(gameObject);
        }

        // Subscribe to scene load so we can reconnect the UI Text each time
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Update()
    {
        if (timerRunning && timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerUI();
        }
        else if (timeRemaining <= 0 && timerRunning)
        {
            timerRunning = false;
            timeRemaining = 0;
            UpdateTimerUI();
            Debug.Log(" Time is up!");
            // You can add: SceneManager.LoadScene("GameOverScene");
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    // Reconnect UI Text after scene change
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (timerText == null)
        {
            // Find a UI Text with tag "TimerText"
            GameObject textObj = GameObject.FindGameObjectWithTag("TimerText");
            if (textObj != null)
                timerText = textObj.GetComponent<Text>();
        }
    }
}
