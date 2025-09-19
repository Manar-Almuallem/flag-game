using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterKeyLoader : MonoBehaviour
{
    public string sceneToLoad; // set in Inspector

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return)) // Enter key
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
