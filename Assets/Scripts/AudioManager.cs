using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance; // Singleton for easy access
    
    [Header("Audio Sources")]
    public AudioSource sfxSource; // For sound effects
    public AudioSource musicSource; // For background music
    
    [Header("Sound Effects")]
    public AudioClip buttonClickSound;
    public AudioClip correctSound;
    //public AudioClip wrongSound;
    public AudioClip gameOverSound;
    public AudioClip winSound;
    
    [Header("Music")]
    public AudioClip backgroundMusic;
    
    [Header("Settings")]
    [Range(0f, 1f)]
    public float sfxVolume = 0.7f;
    [Range(0f, 1f)]
    public float musicVolume = 0.3f;
    
    void Awake()
    {
        // Singleton pattern - only one AudioManager exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persists between scenes
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // Set volumes
        sfxSource.volume = sfxVolume;
        musicSource.volume = musicVolume;
    }
    
    void Start()
    {
        PlayMusic();
    }
    
    // Play background music (looping)
    public void PlayMusic()
    {
        if (backgroundMusic != null && !musicSource.isPlaying)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
    
    // Stop music
    public void StopMusic()
    {
        musicSource.Stop();
    }
    
    // Play one-shot sound effects
    public void PlayButtonClick()
    {
        if (buttonClickSound != null)
            sfxSource.PlayOneShot(buttonClickSound);
    }
    
    public void PlayCorrect()
    {
        if (correctSound != null)
            sfxSource.PlayOneShot(correctSound);
    }
    
    // public void PlayWrong()
    // {
    //     if (wrongSound != null)
    //         sfxSource.PlayOneShot(wrongSound);
    // }
    
    public void PlayGameOver()
    {
        if (gameOverSound != null)
            sfxSource.PlayOneShot(gameOverSound);
    }
    
    public void PlayWin()
    {
        if (winSound != null)
            sfxSource.PlayOneShot(winSound);
    }
}