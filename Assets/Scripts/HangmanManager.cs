using System.Collections.Generic;
using UnityEngine;

public class HangmanManager : MonoBehaviour
{
    [Header("Hangman Body Parts (in order)")]
    public List<GameObject> bodyParts; // Rope, Head, Body, LeftArm, RightArm, LeftLeg, RightLeg
    
    private int wrongGuessCount = 0;
    private int maxWrongGuesses = 7; // 7 body parts
    
    void Start()
    {
        ResetHangman();
    }
    
    public void ResetHangman()
    {
        wrongGuessCount = 0;
        
        // Hide all body parts
        foreach (GameObject part in bodyParts)
        {
            part.SetActive(false);
        }
    }
    
    public void AddBodyPart()
    {
        if (wrongGuessCount < bodyParts.Count)
        {
            // Show next body part
            bodyParts[wrongGuessCount].SetActive(true);
            wrongGuessCount++;
            
            Debug.Log($"Wrong guess #{wrongGuessCount} - Body part added");
            
            // Check if hangman is complete (game over)
            if (wrongGuessCount >= maxWrongGuesses)
            {
                OnHangmanComplete();
            }
        }
    }
    
    void OnHangmanComplete()
    {
        Debug.Log("💀 HANGMAN COMPLETE! GAME OVER!");
        // TODO: Trigger game over screen, show correct word
    }
    
    public int GetWrongGuessCount()
    {
        return wrongGuessCount;
    }
    
    public bool IsGameOver()
    {
        return wrongGuessCount >= maxWrongGuesses;
    }
}