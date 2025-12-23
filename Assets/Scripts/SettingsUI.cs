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
        animator.Play("Settings_Out");
        Invoke(nameof(Hide), 0.25f);
    }

    void Hide()
    {
        gameObject.SetActive(false);
    }
}
