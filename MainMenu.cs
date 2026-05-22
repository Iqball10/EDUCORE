using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void LevelMenu()
    {
        SceneManager.LoadScene("LevelScene");
    }

    public void OpenSettings()
    {
        Debug.Log("Settings dibuka");
        // nanti bisa buka panel settings
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Quit"); // cuma jalan di build
    }
}   