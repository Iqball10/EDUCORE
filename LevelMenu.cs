using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelMenu : MonoBehaviour
{
    public void Level1()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void Level2()
    {
        SceneManager.LoadScene("Level 1");
        // nanti bisa buka panel settings
    }

    public void Level3()
    {
        SceneManager.LoadScene("Level 2");// cuma jalan di build
    }

    public void Back()
    {
        SceneManager.LoadScene("MainMenu");
    }
}   