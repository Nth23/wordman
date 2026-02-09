using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Word Display")]
    public List<GameObject> letterTiles; // Max 8 tiles
    private List<TextMeshProUGUI> letterTexts;
    private List<bool> lockedTiles; // Track which tiles are locked

    [Header("Keyboard")]
    public List<Button> keyboardButtons; // All 26 letter buttons
    public Button backspaceButton;
    public Button submitButton;
    private Dictionary<char, Button> letterButtonMap;

    [Header("References")]
    public WordManager wordManager;
    public HangmanManager hangmanManager;

    [Header("Colors")]
    public Color correctColor = new Color(0.0f, 0.85f, 0.4f);      // #6BD975
    public Color wrongPositionColor = Color.yellow; // #C9B458
    public Color wrongColor = Color.gray;          // #4A4A4A
    public Color defaultColor = new Color(0.17f, 0.17f, 0.17f); // #2C2C2C

    [Header("Submit Button")]
    public TextMeshProUGUI submitButtonText;
    public Color submitEnabledColor = new Color(1f, 0.42f, 0.42f); // Coral #FF6B6B
    public Color submitDisabledColor = Color.gray;
    public Color submitInvalidColor = Color.red;

    [Header("Win/Loss Screens")]
    public GameObject winScreen;
    // public TextMeshProUGUI winStreakText;
    public Button nextWordButton;
    public GameObject gameOverScreen;
    public GameObject wordDisplayReveal;
    public Button tryAgainButton;

    [Header("In-Game Menu")]
    public GameObject menuPanel; // The panel that pops up
    public Button menuButton;    // Button to open it
    public Button resumeButton;  // Button to close it
    public Button quitButton;    // Button to go back to main menu

    [Header("Quit Confirmation")]
    public GameObject quitConfirmPanel; // The "Are you sure?" popup
    public Button yesButton;            // Confirm quit
    public Button noButton;

    [Header("Streak Display")]
    public TextMeshProUGUI currentStreakText;
    public TextMeshProUGUI highScoreText;
    private int currentStreak = 0;
    private int highScore = 0;

    private bool isCurrentGuessValid = false;

    private string currentWord;
    private int wordLength;
    private List<char> currentGuess; // What player has typed
    // private int currentTypingIndex; // Where to type next (skips locked tiles)

    void Start()
    {
        letterTexts = new List<TextMeshProUGUI>();
        foreach (GameObject tile in letterTiles)
        {
            letterTexts.Add(tile.GetComponentInChildren<TextMeshProUGUI>());
        }

        SetupKeyboard();
        SetupNewWord();
        // ApplyDifficulty();

        nextWordButton.onClick.AddListener(OnNextWordClicked);
        tryAgainButton.onClick.AddListener(OnTryAgainClicked);
        menuButton.onClick.AddListener(OnMenuButtonClicked);
        resumeButton.onClick.AddListener(OnResumeClicked);
        quitButton.onClick.AddListener(OnQuitClicked);
        yesButton.onClick.AddListener(OnQuitConfirmed);
        noButton.onClick.AddListener(OnQuitCancelled);


        UpdateStreakDisplay();


    }

    void SetupKeyboard()
    {
        letterButtonMap = new Dictionary<char, Button>();

        foreach (Button btn in keyboardButtons)
        {
            string buttonText = btn.GetComponentInChildren<TextMeshProUGUI>().text;
            char letter = buttonText[0];

            letterButtonMap[letter] = btn;
            btn.onClick.AddListener(() => OnLetterClicked(letter));
        }

        // Backspace and Submit
        backspaceButton.onClick.AddListener(OnBackspaceClicked);
        submitButton.onClick.AddListener(OnSubmitClicked);
    }

    public void SetupNewWord()
    {
        currentWord = wordManager.GetCurrentWord();
        wordLength = wordManager.GetWordLength();

        // Initialize
        currentGuess = new List<char>();
        lockedTiles = new List<bool>();


        for (int i = 0; i < wordLength; i++)
        {
            currentGuess.Add('_');
            lockedTiles.Add(false);
        }

        // Show/hide tiles
        for (int i = 0; i < letterTiles.Count; i++)
        {
            if (i < wordLength)
            {
                letterTiles[i].SetActive(true);
                letterTexts[i].text = "";
                SetTileColor(i, defaultColor);
            }
            else
            {
                letterTiles[i].SetActive(false);
            }
        }

        ResetKeyboard();
        ApplyDifficulty();
        UpdateSubmitButton();
        hangmanManager.ResetHangman();
    }

    void OnLetterClicked(char letter)
    {
        // Find next unlocked tile
        int targetIndex = GetNextUnlockedTile();

        if (targetIndex == -1) return; // All tiles filled or locked

        // Add letter to guess
        currentGuess[targetIndex] = letter;
        letterTexts[targetIndex].text = letter.ToString();

        UpdateSubmitButton();
    }

    void OnBackspaceClicked()
    {
        // Find last filled unlocked tile
        int targetIndex = GetLastFilledUnlockedTile();

        if (targetIndex == -1) return; // Nothing to erase

        // Clear it
        currentGuess[targetIndex] = '_';
        letterTexts[targetIndex].text = "";

        UpdateSubmitButton();
    }

    void OnSubmitClicked()
    {
        if (!IsGuessComplete()) return;

        if (!isCurrentGuessValid)
        {
            Debug.Log("❌ Cannot submit - not a valid word!");
            return;
        }

        // Check each position and update feedback
        for (int i = 0; i < wordLength; i++)
        {
            if (lockedTiles[i]) continue; // Skip already locked tiles

            char guessedLetter = currentGuess[i];
            char correctLetter = currentWord[i];

            if (guessedLetter == correctLetter)
            {
                // CORRECT POSITION - LOCK IT
                lockedTiles[i] = true;
                SetTileColor(i, correctColor);
                SetKeyboardButtonColor(guessedLetter, correctColor);   
            }
            else if (currentWord.Contains(guessedLetter.ToString()))
            {
                // WRONG POSITION - Yellow feedback
                SetKeyboardButtonColor(guessedLetter, wrongPositionColor);
                ClearTile(i);
            }
            else
            {
                // NOT IN WORD - Gray feedback
                SetKeyboardButtonColor(guessedLetter, wrongColor);
                ClearTile(i);
            }
        }

        // Check if word is NOW complete after this guess
        if (IsWordComplete())
        {
            // WIN! Word solved!
            OnWinRound();
        }
        else
        {
            // Word NOT complete - this guess failed
            // Add body part and check game over
            hangmanManager.AddBodyPart();

            if (hangmanManager.IsGameOver())
            {
                OnGameOver();
                return;
            }
        }

        UpdateSubmitButton();
    }

    // void DisableKeyboardButton(char letter)
    // {
    //     if (!letterButtonMap.ContainsKey(letter)) return;

    //     Button btn = letterButtonMap[letter];
    //     btn.interactable = false; // Grays out and disables clicking
    // }

    void ClearTile(int index)
    {
        currentGuess[index] = '_';
        letterTexts[index].text = "";
        SetTileColor(index, defaultColor);
    }

    void SetTileColor(int index, Color color)
    {
        Image tileImage = letterTiles[index].GetComponent<Image>();
        if (tileImage != null)
        {
            tileImage.color = color;
        }
    }

    void SetKeyboardButtonColor(char letter, Color color)
    {
        if (!letterButtonMap.ContainsKey(letter)) return;

        Button btn = letterButtonMap[letter];

        // Change the Image color
        Image btnImage = btn.GetComponent<Image>();
        if (btnImage != null)
        {
            btnImage.color = color;
        }

        // ALSO update the Button's ColorBlock
        ColorBlock colors = btn.colors;
        colors.normalColor = color;
        colors.highlightedColor = color * 1.2f; // Slightly brighter on hover
        colors.pressedColor = color * 0.8f;     // Slightly darker on press
        colors.disabledColor = color * 0.7f;    // Darker when disabled
        btn.colors = colors;
    }

    void ResetKeyboard()
    {
        foreach (Button btn in keyboardButtons)
        {
            // Reset Image color
            Image btnImage = btn.GetComponent<Image>();
            if (btnImage != null)
            {
                btnImage.color = defaultColor;
            }

            // Reset Button ColorBlock
            ColorBlock colors = btn.colors;
            colors.normalColor = defaultColor;
            colors.highlightedColor = defaultColor * 1.2f;
            colors.pressedColor = defaultColor * 0.8f;
            colors.disabledColor = defaultColor * 0.7f;
            btn.colors = colors;
        }
    }

    void UpdateSubmitButton()
    {
        bool isComplete = IsGuessComplete();

        if (!isComplete)
        {
            // Not all tiles filled
            submitButton.interactable = false;
            submitButtonText.text = "SUBMIT";
            SetSubmitButtonColor(submitDisabledColor);
            isCurrentGuessValid = false;
        }
        else
        {
            // All tiles filled - check if it's a valid word
            string guessedWord = GetCurrentGuessAsString();
            isCurrentGuessValid = wordManager.IsValidWord(guessedWord);

            if (isCurrentGuessValid)
            {
                // Valid word - allow submission
                submitButton.interactable = true;
                submitButtonText.text = "SUBMIT";
            }
            else
            {
                // Invalid word - block submission
                submitButton.interactable = false;
                submitButtonText.text = "NOT A WORD";
                SetSubmitButtonColor(submitInvalidColor);
            }
        }
    }

    bool IsGuessComplete()
    {
        // Check if all unlocked tiles are filled
        for (int i = 0; i < wordLength; i++)
        {
            if (!lockedTiles[i] && currentGuess[i] == '_')
            {
                return false;
            }
        }
        return true;
    }

    bool IsWordComplete()
    {
        // Check if all tiles are locked
        for (int i = 0; i < wordLength; i++)
        {
            if (!lockedTiles[i]) return false;
        }
        return true;
    }

    int GetNextUnlockedTile()
    {
        for (int i = 0; i < wordLength; i++)
        {
            if (!lockedTiles[i] && currentGuess[i] == '_')
            {
                return i;
            }
        }
        return -1;
    }

    int GetLastFilledUnlockedTile()
    {
        for (int i = wordLength - 1; i >= 0; i--)
        {
            if (!lockedTiles[i] && currentGuess[i] != '_')
            {
                return i;
            }
        }
        return -1;
    }

    string GetCurrentGuessAsString()
    {
        string word = "";
        for (int i = 0; i < wordLength; i++)
        {
            word += currentGuess[i];
        }
        return word;
    }

    void SetSubmitButtonColor(Color color)
    {
        Image btnImage = submitButton.GetComponent<Image>();
        if (btnImage != null)
        {
            btnImage.color = color;
        }
    }

    void OnGameOver()
    {
        Debug.Log("💀 GAME OVER! The word was: " + currentWord);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
        }
        //Set Streak to 0 (lose streak)
        ResetStreak();

        // Show the correct word in tiles
        ShowWordReveal();

        // Show game over screen
        gameOverScreen.SetActive(true);

        // Disable game controls
        foreach (Button btn in keyboardButtons)
        {
            btn.interactable = false;
        }
        submitButton.interactable = false;
        backspaceButton.interactable = false;
    }

    void OnWinRound()
    {
        Debug.Log("🎉 YOU WIN! Word complete!");

        
        IncrementStreak();

        // Show win screen
        winScreen.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayWin();
        }

        // Disable game controls
        submitButton.interactable = false;
        backspaceButton.interactable = false;
    }

    public void OnNextWordClicked()
    {
        // Hide win screen
        winScreen.SetActive(false);

        // Load new word
        wordManager.SelectNewWord();
        SetupNewWord();

        // Re-enable controls
        submitButton.interactable = false; // Will enable when tiles filled
        backspaceButton.interactable = true;
        foreach (Button btn in keyboardButtons)
        {
            btn.interactable = true;
        }
    }

    public void OnTryAgainClicked()
    {
        // Hide game over screen
        gameOverScreen.SetActive(false);
        wordDisplayReveal.SetActive(false);

        // Load new word
        wordManager.SelectNewWord();
        SetupNewWord();
        // Re-enable controls
        submitButton.interactable = false;
        backspaceButton.interactable = true;
        foreach (Button btn in keyboardButtons)
        {
            btn.interactable = true;
        }
    }

    void ShowWordReveal()
    {
        // Activate the reveal display
        wordDisplayReveal.SetActive(true);

        // Get tiles from reveal display (children of wordDisplayReveal)
        List<GameObject> revealTiles = new List<GameObject>();
        foreach (Transform child in wordDisplayReveal.transform)
        {
            if (child.gameObject.name.Contains("LetterTile"))
            {
                revealTiles.Add(child.gameObject);
            }
        }

        // Show all letters of the correct word
        for (int i = 0; i < currentWord.Length; i++)
        {
            if (i < revealTiles.Count)
            {
                revealTiles[i].SetActive(true);

                // Fill with letter
                TextMeshProUGUI tileText = revealTiles[i].GetComponentInChildren<TextMeshProUGUI>();
                if (tileText != null)
                {
                    tileText.text = currentWord[i].ToString();
                    tileText.color = Color.white; // White text
                }

                // Make tile green (show correct answer)
                Image tileImage = revealTiles[i].GetComponent<Image>();
                if (tileImage != null)
                {
                    tileImage.color = correctColor; // Green background
                }
            }
        }

        // Hide extra tiles if word is shorter than 8 letters
        for (int i = currentWord.Length; i < revealTiles.Count; i++)
        {
            revealTiles[i].SetActive(false);
        }
    }

    void UpdateStreakDisplay()
    {
        currentStreakText.text = $"{currentStreak}";
        highScoreText.text = $"{highScore}";
    }

    void IncrementStreak()
    {
        currentStreak++;

        // Update high score if current streak is higher
        if (currentStreak > highScore)
        {
            highScore = currentStreak;
        }

        UpdateStreakDisplay();
    }

    void ResetStreak()
    {
        currentStreak = 0;
        UpdateStreakDisplay();
    }
    void ApplyDifficulty()
    {
        // Get saved difficulty (default to Medium if not set)
        int difficulty = PlayerPrefs.GetInt("SelectedDifficulty", 1);

        int lettersToEliminate = 0;

        switch (difficulty)
        {
            case 0: // Easy
                lettersToEliminate = 4;
                Debug.Log("Difficulty: EASY - Eliminating 4 letters");
                break;
            case 1: // Medium
                lettersToEliminate = 2;
                Debug.Log("Difficulty: MEDIUM - Eliminating 2 letters");
                break;
            case 2: // Hard
                lettersToEliminate = 0;
                Debug.Log("Difficulty: HARD - No letters eliminated");
                break;
        }

        if (lettersToEliminate > 0)
        {
            EliminateRandomLetters(lettersToEliminate);
        }
    }

    void EliminateRandomLetters(int count)
    {
        // Get current word's letters
        string currentWord = wordManager.GetCurrentWord();
        Debug.Log($"📝 Current word: {currentWord}");

        // Find letters NOT in the current word
        List<char> availableLetters = new List<char>();
        for (char c = 'A'; c <= 'Z'; c++)
        {
            if (!currentWord.Contains(c.ToString()))
            {
                availableLetters.Add(c);
            }
        }

        Debug.Log($"💡 Eliminating {count} letters from {availableLetters.Count} available");

        // Shuffle and pick random letters to eliminate
        for (int i = 0; i < count && availableLetters.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableLetters.Count);
            char letterToEliminate = availableLetters[randomIndex];

            Debug.Log($"❌ Eliminating letter: {letterToEliminate}");

            // Gray out this button (same way we do for wrong guesses)
            // Gray out this button (same way we do for wrong guesses)
            if (letterButtonMap.ContainsKey(letterToEliminate))
            {
                Button btn = letterButtonMap[letterToEliminate];

                // Change the Image color (background)
                Image btnImage = btn.GetComponent<Image>();
                if (btnImage != null)
                {
                    btnImage.color = wrongColor; // Gray color
                }

                // ALSO update the Button's ColorBlock for disabled state
                ColorBlock colors = btn.colors;
                colors.normalColor = wrongColor;
                colors.highlightedColor = wrongColor;
                colors.pressedColor = wrongColor;
                colors.disabledColor = wrongColor;
                btn.colors = colors;

                // Disable the button
                // btn.interactable = false;

                Debug.Log($"✅ Successfully eliminated: {letterToEliminate}");
            }

            availableLetters.RemoveAt(randomIndex);
        }
    }

    void OnMenuButtonClicked()
    {
        menuPanel.SetActive(true);
        // Pause game logic if needed (e.g., stop timers, disable input)
        Time.timeScale = 0f; // This will pause the game
    }

    void OnResumeClicked()
    {
        menuPanel.SetActive(false);
        // Resume game logic
        Time.timeScale = 1f; // This will resume the game
    }

    void OnQuitClicked()
    {
        // Hide menu panel, show confirmation
        menuPanel.SetActive(false);
        quitConfirmPanel.SetActive(true);
    }

    void OnQuitConfirmed()
    {
        // YES - Go to main menu
        Time.timeScale = 1f; // Unpause before leaving
        SceneManager.LoadScene("MainMenu");
    }

    void OnQuitCancelled()
    {
        // NO - Go back to menu panel
        quitConfirmPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    public void OnBackClicked()
    {
        // Go back to main menu
        Time.timeScale = 1f; // Unpause before leaving
        SceneManager.LoadScene("DifficultySelection");
    }
    

}