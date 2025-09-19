using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalWinUI : MonoBehaviour
{
    public GameObject winPanel;  // اسحب Panel فيه نص + أزرار

    public void ShowWin()
    {
        if (winPanel) winPanel.SetActive(true);
        Time.timeScale = 0f; // اختياري: إيقاف اللعبة
    }

    public void RestartFinal()
    {
        Time.timeScale = 1f;
        Scene s = SceneManager.GetActiveScene();
        SceneManager.LoadScene(s.buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
