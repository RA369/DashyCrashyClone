using UnityEngine;

public class GameStart : MonoBehaviour
{
    void Awake()
    {
        Time.timeScale = 0;
    }

    public void GameStartClicked()
    {
        Time.timeScale = 1;
    }

    public void GamePauseCliked()
    {
        Time.timeScale = 0;
    }
}
