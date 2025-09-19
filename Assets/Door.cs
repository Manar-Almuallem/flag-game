using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public string sceneToLoad = "New Scene";  // Name of the scene to load
    private bool nearDoor = false;
    private LavenderCollector playerCollector;

    void Update()
    {
        if (nearDoor && Input.GetKeyDown(KeyCode.E))
        {
            if (playerCollector != null && playerCollector.GetLavenderCount() > 0)
            {
                // Subtract 1 lavender
                playerCollector.UseLavender();

                // Load the next scene
                SceneManager.LoadScene(sceneToLoad);
            }
            else
            {
                //Debug.Log("You need at least 1 lavender to enter!");
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            nearDoor = true;
            playerCollector = collision.gameObject.GetComponent<LavenderCollector>();
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            nearDoor = false;
            playerCollector = null;
        }
    }
}

