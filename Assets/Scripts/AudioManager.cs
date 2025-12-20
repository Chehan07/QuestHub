using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource uiSource;     // clicks
    public AudioSource musicSource;  // music + win/lose

    [Header("Audio Clips")]
    public AudioClip clickSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip backgroundMusic;

    private bool musicStarted = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    // ---------- UI ----------
    public void PlayClick()
    {
        if (uiSource != null && clickSound != null)
            uiSource.PlayOneShot(clickSound);
    }

    // ---------- MUSIC ----------
    public void PlayBackgroundMusic()
    {
        if (musicStarted) return;

        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
        musicStarted = true;
    }

    // ---------- GAME EVENTS ----------
    public void PlayWin()
    {
        musicSource.Stop();
        musicSource.PlayOneShot(winSound);
    }

    public void PlayLose()
    {
        musicSource.Stop();
        musicSource.PlayOneShot(loseSound);
    }

    public void StopGameSounds()
    {
        musicSource.Stop();
    }
    public void StopBackgroundMusic()
    {
        if (musicSource.isPlaying)
            musicSource.Stop();

        musicStarted = false;
    }
}
