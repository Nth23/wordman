using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial Panel")]
    public GameObject tutorialPanel;
    
    [Header("Slides")]
    public GameObject[] slides; // Array of 4 slide containers
    
    [Header("UI Elements")]
    public TextMeshProUGUI pageIndicator; // "1 / 4"
    public Button leftArrowButton;
    public Button rightArrowButton;
    public Button backButton;
    
    private int currentSlideIndex = 0;
    private int totalSlides = 4;
    
    void Start()
    {
        leftArrowButton.onClick.AddListener(OnLeftArrow);
        rightArrowButton.onClick.AddListener(OnRightArrow);
        backButton.onClick.AddListener(OnBackClicked);
    }
    
    public void ShowTutorial()
    {
        tutorialPanel.SetActive(true);
        currentSlideIndex = 0;
        UpdateSlide();
    }
    
    void OnLeftArrow()
    {
        currentSlideIndex--;
        if (currentSlideIndex < 0) currentSlideIndex = totalSlides - 1;
        UpdateSlide();
    }
    
    void OnRightArrow()
    {
        currentSlideIndex++;
        if (currentSlideIndex >= totalSlides) currentSlideIndex = 0;
        UpdateSlide();
    }
    
    void UpdateSlide()
    {
        // Hide all slides
        foreach (GameObject slide in slides)
        {
            slide.SetActive(false);
        }
        
        // Show current slide
        slides[currentSlideIndex].SetActive(true);
        
        // Update page indicator
        pageIndicator.text = $"{currentSlideIndex + 1} / {totalSlides}";
    }
    
    void OnBackClicked()
    {
        // Just close the tutorial popup
        // Don't mark as seen - let MenuManager handle that on first auto-show
        tutorialPanel.SetActive(false);
    }
}