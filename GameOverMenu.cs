using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Restart()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void Setting()
    {
        SceneManager.LoadScene("LevelMenu");
    }

     

    public void Back()
    {
        SceneManager.LoadScene("MainMenu");// cuma jalan di build
    }
}   