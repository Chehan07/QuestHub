using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PlayerDot : MonoBehaviour
{
    public int level = 1;

    public float baseTime = 10f;
    public float timeDecreasePerLevel = 1f;

    public TMP_Text levelText;


    public float speed = 5f;
    public bool isGameOver = false;
    public float timeToSurvive = 10f;
    public TMP_Text timerText;
    public TMP_Text messageText;
    public GameObject restartButton;
    public GameObject menuButton;
    public GameObject quitButton;
    public GameObject nextLevelButton;
    void Start()
    {
        AudioManager.instance.StopBackgroundMusic();
        level = PlayerPrefs.GetInt("CurrentLevel", 1);

        timeToSurvive = Mathf.Max(
        3f,
        baseTime - (level - 1) * timeDecreasePerLevel);

        levelText.text = "Level " + level;
        timerText.text = "Time: " + Mathf.Ceil(timeToSurvive);
    }

    void Update()
    {
        if (GameManager.instance.state != GameState.Playing)
            return;
        if (isGameOver)
            return;

        timeToSurvive -= Time.deltaTime;
        timerText.text = "Time: " + Mathf.Ceil(timeToSurvive);

        if (timeToSurvive <= 0f)
        {
            int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

            if (level >= unlockedLevel)
            {
                PlayerPrefs.SetInt("UnlockedLevel", level + 1);
            }

            //UIFeedback.instance?.Punch();
            //AudioManager.instance.PlayWin();
            //CameraShake.instance?.Shake();
            //HitStop.instance?.Stop();
            GameManager.instance?.Win();


            messageText.text = "LEVEL " + level + " COMPLETE!";
            isGameOver = true;
            //PlayerPrefs.SetInt("Level", level + 1);

            restartButton.SetActive(true);
            menuButton.SetActive(true);
            quitButton.SetActive(true);
            nextLevelButton.SetActive(true);
            //return;
        }
        if (Input.GetMouseButton(0))
        {
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            touchPosition.z = 0f;

            transform.position = Vector2.MoveTowards(
                transform.position,
                touchPosition,
                speed * Time.deltaTime
            );
        }

        //Keyboatd Movement Code

        //float moveX = Input.GetAxisRaw("Horizontal");
        //float moveY = Input.GetAxisRaw("Vertical");

        //Vector2 movement = new Vector2(moveX, moveY).normalized;
        //transform.Translate(movement * speed * Time.deltaTime);

    }
    public void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            //UIFeedback.instance?.Punch();
            //AudioManager.instance.PlayLose();
            //CameraShake.instance?.Shake();
            //HitStop.instance?.Stop();
            GameManager.instance?.Lose();

            messageText.text = "GAME OVER"; ;
            isGameOver = true;
            restartButton.SetActive(true);
            menuButton.SetActive(true);
            quitButton.SetActive(true);
        }
    }
    public void RestartGame()
    {
        AudioManager.instance.StopGameSounds(); // stops win/lose
        AudioManager.instance.PlayClick();      // click sound
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
   
    public void GoToMainMenu()
    {
        AudioManager.instance.StopGameSounds(); // stops win/lose
        AudioManager.instance.PlayClick();      // click sound
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        AudioManager.instance.StopGameSounds(); // stops win/lose
        AudioManager.instance.PlayClick();      // click sound
        Application.Quit();
    }
    public void NextLevel()
    {
        AudioManager.instance.StopGameSounds(); // stops win/lose
        AudioManager.instance.PlayClick();      // click sound
        //PlayerPrefs.SetInt("Level", level + 1);
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        PlayerPrefs.SetInt("CurrentLevel", unlockedLevel);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


}



