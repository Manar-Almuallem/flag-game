using System.Diagnostics;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public int lavenderCount;
    public Vector3 playerPosition;

    public void SaveGame(GameObject player)
    {
        PlayerPrefs.SetInt("Lavender", lavenderCount);
        PlayerPrefs.SetFloat("PosX", player.transform.position.x);
        PlayerPrefs.SetFloat("PosY", player.transform.position.y);
        PlayerPrefs.SetFloat("PosZ", player.transform.position.z);
        PlayerPrefs.Save();
        UnityEngine.Debug.Log("Game Saved");
    }

    public void LoadGame(GameObject player)
    {
        if (PlayerPrefs.HasKey("Lavender"))
        {
            lavenderCount = PlayerPrefs.GetInt("Lavender");
            float x = PlayerPrefs.GetFloat("PosX");
            float y = PlayerPrefs.GetFloat("PosY");
            float z = PlayerPrefs.GetFloat("PosZ");
            player.transform.position = new Vector3(x, y, z);
            UnityEngine.Debug.Log("Game Loaded");
        }
        else
        {
            UnityEngine.Debug.Log("No Save Found");
        }
    }

    public void ClearSave()
    {
        PlayerPrefs.DeleteAll();
        UnityEngine.Debug.Log("Save Cleared");
    }
}

