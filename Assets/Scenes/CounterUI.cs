using UnityEngine;
using TMPro;

public class CounterUI : MonoBehaviour
{
    public TMP_Text lavenderText;
   

    void Update()
    {
        lavenderText.text = "Lavenders: " + GameManager.Instance.lavenderCount;
     
    }
}
