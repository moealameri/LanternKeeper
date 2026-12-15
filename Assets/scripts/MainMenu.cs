using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "Game";

    public void StartGame()
    {
        PlayerMovement.LivesLeft = PlayerMovement.MaxLives;
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit pressed. This only closes the game in a build.");
    }
}