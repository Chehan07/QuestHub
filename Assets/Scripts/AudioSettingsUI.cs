using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    public Toggle musicToggle;
    public Toggle sfxToggle;

    void Start()
    {
        // Load saved values (default ON)
        musicToggle.isOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        sfxToggle.isOn   = PlayerPrefs.GetInt("SfxOn", 1) == 1;

        Apply();
    }

    public void Apply()
    {
        // Tell AudioManager what to do
        AudioManager.instance.musicOn = musicToggle.isOn;
        AudioManager.instance.sfxOn   = sfxToggle.isOn;

        // Save settings
        PlayerPrefs.SetInt("MusicOn", musicToggle.isOn ? 1 : 0);
        PlayerPrefs.SetInt("SfxOn", sfxToggle.isOn ? 1 : 0);

        // Apply music immediately
        if (!musicToggle.isOn)
            AudioManager.instance.musicSource.Stop();
        else
            AudioManager.instance.PlayBackgroundMusic();
    }
}
