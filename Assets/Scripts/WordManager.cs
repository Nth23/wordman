using System.Collections.Generic;
using UnityEngine;

public class WordManager : MonoBehaviour
{
    [Header("Word Pool")]
    private List<string> answerPool = new List<string>
    {
        // ===== 3-LETTER WORDS (10% - Breathers) =====
        "BET", "CAP", "LIT", "FAM", "OGA", "ABI", "SUS","BRO",
        "LOL", "OMG", "TBH", "IRL", "SMH", "ATE", 
        "BIG", "MID", "POV",

        // ===== 4-LETTER WORDS (70% - Core Difficulty) =====
        "SAPA", "JAPA", "RIZZ", "VIBE", "FLEX", "CHOP", "GIST", "MENT", "SOFT",
        "SIMP", "STAN", "YEET", "WOKE", "GOAT", "FOMO", "COOK", "SHEY", "ABEG",
        "KNACK", "YARN", "TUSH", "BOBO", "DRAG", "SLAY", "MOOD", "FIRE", "BEEF",
        "HYPE", "CLAP", "COPE", "RAGE", "NEPO", "MEME", "EDGY", "BETA", "PEAK", "PADI",
        "NOOB", "GANG", "AURA",

        // ===== 5-LETTER WORDS (70% - Core Difficulty) =====
        "BASED", "SALTY", "SLAPS", "SQUAD", "GHOST", "SHARP", "NOCAP", "VIBES",
        "EXTRA", "FASHI", "WHINE", "GRIND", "AJEBO", "CHOKE", "VALID",
        "ALPHA", "SIGMA", "RATIO", "TOUCH", "GRASS",
        "KAREN", "SNACK", "BROKE", "GUCCI", "DOUGH", "ZESTY",

        // ===== 6-LETTER WORDS (70% - Core Difficulty) =====
        "WAHALA", "GINGER", "DELULU", "CRINGE", "SAVAGE",
        "GLOWUP", "TIKTOK", "PERIOD",
        "LOWKEY", "HIGHKEY", "CLUTCH", "UNWELL", "BOUJEE", "GAGGED",
        "HUMBLE", "STREAK", "STREAM", 

        // ===== 7-LETTER WORDS (20% - Challenge) =====
        "SKIBIDI", "CLOCKIT", "THIRSTY", "NORMIES",
        "FLEXING", "DISCORD", "ROTTING",  "TOUCHED", "STALKER", "SIDEEYE",

        // ===== 8-LETTER WORDS (Super Rare - Extra Challenge) =====
        "SNAPCHAT", "WHATSAPP", "CLAPBACK", "AURAFARM"
    };
    [Header("Valid Guesses (What players can type)")]
    private HashSet<string> validGuesses = new HashSet<string>();

    public bool IsValidWord(string word)
    {
        // Check if the word exists in our word pool
        return validGuesses.Contains(word.ToUpper());
    }

    private string currentWord;
    private int wordLength;

    void Awake()
    {
        LoadValidWords();
    }
    void Start()
    {
        SelectNewWord();
    }
    

    public void SelectNewWord()
{
    // Weighted random selection based on word length
    // 3-letter: 8%, 4-letter: 33%, 5-letter: 29%, 6-letter: 21%, 7-letter: 7%, 8-letter: 2%
    
    int randomWeight = Random.Range(0, 100);
    int targetLength;
    
    if (randomWeight < 8)           // 0-7 = 8% (rare breather)
    {
        targetLength = 3;
    }
    else if (randomWeight < 41)     // 8-40 = 33% (most common)
    {
        targetLength = 4;
    }
    else if (randomWeight < 70)     // 41-69 = 29% (very common)
    {
        targetLength = 5;
    }
    else if (randomWeight < 91)     // 70-90 = 21% (common)
    {
        targetLength = 6;
    }
    else if (randomWeight < 98)     // 91-97 = 7% (rare challenge)
    {
        targetLength = 7;
    }
    else                            // 98-99 = 2% (super rare boss!)
    {
        targetLength = 8;
    }
    
    // Get all words of target length
    List<string> wordsOfLength = new List<string>();
    foreach (string word in answerPool)
    {
        if (word.Length == targetLength)
        {
            wordsOfLength.Add(word);
        }
    }
    
    // Pick random word from this length
    if (wordsOfLength.Count > 0)
    {
        currentWord = wordsOfLength[Random.Range(0, wordsOfLength.Count)].ToUpper();
    }
    else
    {
        // Fallback: if no words of that length, pick any word
        currentWord = answerPool[Random.Range(0, answerPool.Count)].ToUpper();
        Debug.LogWarning($"No words of length {targetLength}, picking random word instead");
    }
    
    wordLength = currentWord.Length;
    Debug.Log($"New word selected: {currentWord} (Length: {wordLength})");
}

    public string GetCurrentWord()
    {
        return currentWord;
    }

    public int GetWordLength()
    {
        return wordLength;
    }

    public bool CheckLetter(char letter)
    {
        // Returns true if letter is in the word
        return currentWord.Contains(letter.ToString());
    }

    public List<int> GetLetterPositions(char letter)
    {
        // Returns all positions where this letter appears
        List<int> positions = new List<int>();

        for (int i = 0; i < currentWord.Length; i++)
        {
            if (currentWord[i] == letter)
            {
                positions.Add(i);
            }
        }

        return positions;
    }

    void LoadValidWords()
{
    // Add all answer pool words to valid guesses
    foreach (string word in answerPool)
    {
        validGuesses.Add(word.ToUpper());
    }
    
    // Load English dictionary from Resources
    TextAsset wordFile = Resources.Load<TextAsset>("english-words");
    
    if (wordFile != null)
    {
        string[] words = wordFile.text.Split('\n');
        foreach (string word in words)
        {
            string cleanWord = word.Trim().ToUpper();
            if (cleanWord.Length >= 3 && cleanWord.Length <= 8)
            {
                validGuesses.Add(cleanWord);
            }
        }
        
        Debug.Log($"Loaded {validGuesses.Count} valid words for guessing");
    }
    else
    {
        Debug.LogWarning("english-words.txt not found in Resources folder!");
    }
}
}