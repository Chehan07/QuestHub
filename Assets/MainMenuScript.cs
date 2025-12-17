using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuScript : MonoBehaviour
{
    public GameObject PlayButton;
    public GameObject QuitButton;
    public GameObject SettingsButton;
    public GameObject continueButton;

    public TextMeshProUGUI highestLevelText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (unlockedLevel > 1)
            continueButton.SetActive(true);
        else
            continueButton.SetActive(false);

        highestLevelText.text = "Highest Level: " + (unlockedLevel - 1);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlayGame()
    {
        PlayerPrefs.SetInt("CurrentLevel", 1);
        PlayerPrefs.SetInt("UnlockedLevel", 1);
        SceneManager.LoadScene("Game");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void OpenSettings()
    {
        SceneManager.LoadScene("Settings");
    }
    public void ContinueGame()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        PlayerPrefs.SetInt("CurrentLevel", unlockedLevel);

        SceneManager.LoadScene("Game");
    }
}
