using UnityEngine;
using UnityEngine.SceneManagement;

public class MenangManager : MonoBehaviour
{
    public void Level1()
    {
        SceneManager.LoadScene("Level 2");
    }

    public void Level2()
    {
        SceneManager.LoadScene("MainMenu");
        // nanti bisa buka panel settings
    }
}