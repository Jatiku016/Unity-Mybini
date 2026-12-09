
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewGameButton : MonoBehaviour
{
    public string gameplaySceneName = "Gameplay";

    public void StartNewGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(gameplaySceneName);
    }
}
