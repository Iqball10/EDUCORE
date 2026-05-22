using UnityEngine;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    public GameObject panel;
    public Text questionText;

    public void ShowQuestion(string question)
    {
        panel.SetActive(true);
        questionText.text = question;
    }

    public void HideQuestion()
    {
        panel.SetActive(false);
    }
}