using System.Diagnostics;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int lavenderCount = 0;
    public int winCount = 0;

    void Awake()
    {
        // Singleton pattern: only one GameManager exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // survives scene changes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Add 1 lavender
    public void AddLavender()
    {
        lavenderCount++;
        UnityEngine.Debug.Log("Lavenders: " + lavenderCount);
    }

    // Add 1 win
    public void AddWin()
    {
        winCount++;
        UnityEngine.Debug.Log("Wins: " + winCount);
    }
    public void RemoveLavender()
    {
        if (lavenderCount > 0)   // prevent going below 0
        {
            lavenderCount--;
          //  Debug.Log("Lavenders: " + lavenderCount);
        }
        else
        {
           // Debug.Log("No lavenders left!");
        }
    }

}
