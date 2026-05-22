using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;


     public GameObject timerUI;

    public Player player;

    void Update()
    {   
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else if (remainingTime < 0)
        {
            remainingTime = 0;

            player.health -= 100;
            

            timerText.color = Color.red;

            
        }

        if(player.health <= 0)
        {
            Die();
        }

        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameoverMenu");
    }

    
}