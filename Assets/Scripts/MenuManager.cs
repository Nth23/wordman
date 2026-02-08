using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [Header("Tutorial")]
    public TutorialManager tutorialManager;

    [Header("Fake Game Popup")]
    public GameObject fakeGamePopup;
    public TextMeshProUGUI popupMessageText; // The text that changes
    public GameObject modalBlocker; // Full-screen UI panel to block clicks when popup is open
    
    private int clickCount = 0; // Track how many times they clicked fake games
    
    // Array of funny messages (gets funnier each time)
    private string[] funnyMessages = new string[]
    {
        "Lol😅 it's all Wordman",
        "Still working on it... (not really) 😂",
        "Bro, it's just Wordman!",
        "Why you keep trying?",
        "Omo, na only Wordman dey here na!",
        "Fine, click Wordman already!",
        "Seriously? Just play Wordman!"
    };
    
    void Start()
    {
        //Check if first time and show tutorial
        if (tutorialManager != null)
        {
            if (PlayerPrefs.GetInt("HasSeenTutorial", 0) == 0)
            {
                tutorialManager.ShowTutorial();
            }
        }
    }
    
    // Wordman button clicked (the REAL game)
    public void OnWordmanClicked()
    {
        SceneManager.LoadScene("DifficultySelection");
    }
    
    // Any fake game button clicked
    public void OnFakeGameClicked()
    {
        // Update message based on how many times they've tried
        if (clickCount < funnyMessages.Length)
        {
            popupMessageText.text = funnyMessages[clickCount];
            clickCount++;
        }
        else
        {
            // After all messages, just keep showing the last one
            popupMessageText.text = "At this point, just play Wordman!";
        }
        
        // Show the popup and enable the modal blocker so nothing else can be clicked
        if (modalBlocker != null)
        {
            modalBlocker.SetActive(true);
        }
        fakeGamePopup.SetActive(true);
        

    }
    
    // Popup back button clicked
    public void OnPopupBackClicked()
    {
        // Hide popup and disable blocker
        fakeGamePopup.SetActive(false);
        if (modalBlocker != null)
        {
            modalBlocker.SetActive(false);
        }
        // Player returns to menu to keep trying 😂
    }
}