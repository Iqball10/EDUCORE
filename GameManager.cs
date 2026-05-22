using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private int clueCount = 0;

    void Awake()
    {
        instance = this;
    }

    public void AddClue()
    {
        clueCount++;
        Debug.Log("Clue: " + clueCount);

        if (clueCount >= 5)
        {
            NextLevel();
        }
    }

    void NextLevel()
    {
        Debug.Log("LEVEL SELESAI!");

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}