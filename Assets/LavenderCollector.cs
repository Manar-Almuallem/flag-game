using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class LavenderCollector : MonoBehaviour
{
    public UnityEngine.UI.Text counterText;      // UI text to show the count
    private int lavenderCount = 0;
    private GameObject currentLavender;  // Lavender the player is colliding with

    void Start()
    {
        // Start counter at 0
        UpdateCounterText();
    }

    void Update()
    {
        // If touching lavender and pressing E
        if (currentLavender != null && Input.GetKeyDown(KeyCode.E))
        {
            lavenderCount++;
            UpdateCounterText();

            // Destroy the lavender
            Destroy(currentLavender);
            currentLavender = null;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Lavender"))
        {
            currentLavender = collision.gameObject;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject == currentLavender)
        {
            currentLavender = null;
        }
    }

    void UpdateCounterText()
    {
        counterText.text = lavenderCount.ToString();
    }
    public int GetLavenderCount()
    {
        return lavenderCount;
    }

    public void UseLavender()
    {
        if (lavenderCount > 0)
        {
            lavenderCount--;
            UpdateCounterText();
        }
    }

}
