using System.Security.Cryptography;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
   public GameObject  container; 
   
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            container.SetActive(true);
            Time.timeScale = 0;
        }
    }

    public void MainMenuButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(".");
    }
}
