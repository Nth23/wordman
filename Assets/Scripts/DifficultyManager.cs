using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DifficultyManager : MonoBehaviour
{
    [Header("Difficulty Containers")]
    public GameObject easyContainer;
    public GameObject mediumContainer;
    public GameObject hardContainer;
    
    [Header("Buttons")]
    public Button leftArrowButton;
    public Button rightArrowButton;
    public Button playButton;
    //public Button backButton;
    
    private int currentDifficultyIndex = 1; // 0=Easy, 1=Medium, 2=Hard (start at Medium)
    
    void Start()
    {
        // Setup button listeners
        leftArrowButton.onClick.AddListener(OnLeftArrow);
        rightArrowButton.onClick.AddListener(OnRightArrow);
        playButton.onClick.AddListener(OnPlayClicked);
        //backButton.onClick.AddListener(OnBackClicked);
        
        // Show initial difficulty
        UpdateDisplay();
    }
    
    void OnLeftArrow()
    {
        currentDifficultyIndex--;
        if (currentDifficultyIndex < 0)
        {
            currentDifficultyIndex = 2; // Wrap to Hard
        }
        UpdateDisplay();
    }
    
    void OnRightArrow()
    {
        currentDifficultyIndex++;
        if (currentDifficultyIndex > 2)
        {
            currentDifficultyIndex = 0; // Wrap to Easy
        }
        UpdateDisplay();
    }
    
    void UpdateDisplay()
    {
        // Hide all containers
        easyContainer.SetActive(false);
        mediumContainer.SetActive(false);
        hardContainer.SetActive(false);
        
        // Show only the selected one
        switch (currentDifficultyIndex)
        {
            case 0:
                easyContainer.SetActive(true);
                break;
            case 1:
                mediumContainer.SetActive(true);
                break;
            case 2:
                hardContainer.SetActive(true);
                break;
        }
    }
    
    void OnPlayClicked()
    {
        // Save selected difficulty to PlayerPrefs
        PlayerPrefs.SetInt("SelectedDifficulty", currentDifficultyIndex);
        PlayerPrefs.Save();
        
        Debug.Log($"Starting game with difficulty: {currentDifficultyIndex} (0=Easy, 1=Medium, 2=Hard)");
        
        // Load gameplay scene
        SceneManager.LoadScene("GamePlay");
    }

    public void OnBackClicked()
    {
        // Go back to main menu
        SceneManager.LoadScene("MainMenu");
    }
}