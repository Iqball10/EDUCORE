using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishMenu : MonoBehaviour
{
    public void Next()
    {
        SceneManager.LoadScene("Level 2");
    }


    public void Back()
    {
        SceneManager.LoadScene("MainMenu");// cuma jalan di build
    }
}   