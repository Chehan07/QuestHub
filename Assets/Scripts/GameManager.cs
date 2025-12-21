using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameState state = GameState.Playing;

    void Awake()
    {
        instance = this;
    }

    public void Win()
    {
        if (state != GameState.Playing) return;

        state = GameState.Win;

        UIFeedback.instance?.Punch();
        CameraShake.instance?.Shake();
        HitStop.instance?.Stop();
        AudioManager.instance?.PlayWin();

    }

    public void Lose()
    {
        if (state != GameState.Playing) return;

        state = GameState.Lose;

        UIFeedback.instance?.Punch();
        CameraShake.instance?.Shake();
        HitStop.instance?.Stop();
        AudioManager.instance?.PlayLose();

    }
}