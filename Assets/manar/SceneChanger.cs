using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [Tooltip("The name of the scene to load after collision")]
    public string sceneToLoad;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the colliding object is the Player
        if (collision.collider.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}