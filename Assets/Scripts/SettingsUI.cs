using UnityEngine;

public class SettingsUI : MonoBehaviour
{
    public Animator animator;

    public void Open()
    {
        gameObject.SetActive(true);
        animator.Play("Settings_In");
    }

    public void Close()
    {
        AudioManager.instance.ApplyAudioState();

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
        AudioManager.instance.SaveSettings();
    }

    public void ToggleSFX(bool value)
    {
        AudioManager.instance.sfxOn = value;
        AudioManager.instance.SaveSettings();
    }

}
