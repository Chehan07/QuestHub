//using UnityEngine;
//using UnityEngine.UI;

//public class SettingsUI : MonoBehaviour
//{
//    public Animator animator;

//    public Toggle musicToggle;
//    public Toggle sfxToggle;

//    public Slider musicSlider;
//    public Slider sfxSlider;
//    public void Open()
//    {
//        gameObject.SetActive(true);
//        // Sync toggle visuals with saved state
//        musicToggle.SetIsOnWithoutNotify(AudioManager.instance.musicOn);
//        sfxToggle.SetIsOnWithoutNotify(AudioManager.instance.sfxOn);

//        musicSlider.SetValueWithoutNotify(
//            PlayerPrefs.GetFloat("MusicVolume", 1f)
//        );
//        sfxSlider.SetValueWithoutNotify(
//            PlayerPrefs.GetFloat("SFXVolume", 1f)
//        );

//        animator.Play("Settings_In");
//    }

//    public void Close()
//    {
//        AudioManager.instance.PlayClick();
//        AudioManager.instance.ApplyAudioState();

//        animator.Play("Settings_Out");
//        Invoke(nameof(Hide), 0.25f);
//    }

//    void Hide()
//    {
//        gameObject.SetActive(false);
//    }
//    public void ToggleMusic(bool value)
//    {
//        AudioManager.instance.musicOn = value;
//        AudioManager.instance.SaveSettings();
//    }

//    public void ToggleSFX(bool value)
//    {
//        AudioManager.instance.sfxOn = value;
//        AudioManager.instance.SaveSettings();
//    }

//    public void OnMusicVolumeChanged(float value)
//    {
//        AudioManager.instance.musicVolume = value;
//        AudioManager.instance.ApplyAudioState();
//        AudioManager.instance.SaveSettings();
//    }

//    public void OnSFXVolumeChanged(float value)
//    {
//        AudioManager.instance.sfxVolume = value;
//        AudioManager.instance.ApplyAudioState();
//        AudioManager.instance.SaveSettings();
//    }
//    void OnEnable()
//    {
//        musicSlider.SetValueWithoutNotify(AudioManager.instance.musicSource.volume);
//        sfxSlider.SetValueWithoutNotify(AudioManager.instance.uiSource.volume);
//    }

//}

using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    public Animator animator;

    public Toggle musicToggle;
    public Toggle sfxToggle;

    public Slider musicSlider;
    public Slider sfxSlider;
    public void Open()
    {
        gameObject.SetActive(true);
        // Sync toggle visuals with saved state
        musicToggle.SetIsOnWithoutNotify(AudioManager.instance.musicOn);
        sfxToggle.SetIsOnWithoutNotify(AudioManager.instance.sfxOn);

        musicSlider.SetValueWithoutNotify(AudioManager.instance.musicVolume);
        sfxSlider.SetValueWithoutNotify(AudioManager.instance.sfxVolume);


        animator.Play("Settings_In");
    }

    public void Close()
    {
        AudioManager.instance.PlayClick();
        //AudioManager.instance.ApplyAudioState();

        animator.Play("Settings_Out");
        Invoke(nameof(Hide), 0.25f);
    }

    void Hide()
    {
        gameObject.SetActive(false);
    }
    public void ToggleMusic(bool value)
    {
        AudioManager.instance.musicOn = value;
        //AudioManager.instance.SaveSettings();
    }

    public void ToggleSFX(bool value)
    {
        AudioManager.instance.sfxOn = value;
        //AudioManager.instance.SaveSettings();
    }

    public void OnMusicVolumeChanged(float value)
    {
        Debug.Log("Music slider value: " + value);
        AudioManager.instance.musicVolume = value;
        AudioManager.instance.musicSource.volume = value;

        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void OnSFXVolumeChanged(float value)
    {
        Debug.Log("SFX slider value: " + value);
        AudioManager.instance.sfxVolume = value;
        AudioManager.instance.uiSource.volume = value;

        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    void OnEnable()
    {
        musicSlider.SetValueWithoutNotify(AudioManager.instance.musicSource.volume);
        sfxSlider.SetValueWithoutNotify(AudioManager.instance.uiSource.volume);
    }

}
