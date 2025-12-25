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
    public bool musicOn;
    public bool sfxOn;

    [Range(0f, 1f)] public float musicVolume = 1f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    void Awake()
    {
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);

        musicSource.volume = musicVol;
        uiSource.volume = sfxVol;

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSettings();
        }
        else
        {
            Destroy(gameObject);
        }
        
    }
    void LoadSettings()
    {
        musicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        sfxOn = PlayerPrefs.GetInt("SFXOn", 1) == 1;

        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetInt("MusicOn", musicOn ? 1 : 0);
        PlayerPrefs.SetInt("SFXOn", sfxOn ? 1 : 0);

        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);

        PlayerPrefs.Save();
    }

    public void ApplyAudioState()
    {
        musicSource.volume = musicVolume;
        uiSource.volume = sfxVolume;

        if (musicOn)
            PlayBackgroundMusic();
        else
            StopBackgroundMusic();
    }

    // ---------- UI ----------
    public void PlayClick()
    {
        if (!sfxOn) return;
        if (uiSource != null && clickSound != null)
            uiSource.PlayOneShot(clickSound);
    }

    // ---------- MUSIC ----------
    public void PlayBackgroundMusic()
    {
        if (!musicOn || musicStarted) return;

        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
        musicStarted = true;
    }
    public void StopBackgroundMusic()
    {
        musicSource.Stop();

        musicStarted = false;
    }

    // ---------- GAME EVENTS ----------
    public void PlayWin()
    {
        musicSource.Stop();
        if (sfxOn)
            musicSource.PlayOneShot(winSound);
    }

    public void PlayLose()
    {
        musicSource.Stop();
        if (sfxOn)
            musicSource.PlayOneShot(loseSound);
    }

    public void StopGameSounds()
    {
        musicSource.Stop();
    }
  
    public void ApplySettings()
    {
        if (musicOn)
            PlayBackgroundMusic();
        else
            StopBackgroundMusic();
    }
    public void SetMusicVolume(float value)
    {
        if (musicSource == null) return;

        musicSource.volume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        if (uiSource == null) return;

        uiSource.volume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

}
