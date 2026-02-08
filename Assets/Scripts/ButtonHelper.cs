using UnityEngine;
using UnityEngine.UI;

public class ButtonHelper : MonoBehaviour
{
    void Start()
    {
        // Find all buttons in scene and add click sound
        Button[] allButtons = FindObjectsOfType<Button>(true);
        
        foreach (Button btn in allButtons)
        {
            btn.onClick.AddListener(() => AudioManager.Instance.PlayButtonClick());
        }
    }   
}

