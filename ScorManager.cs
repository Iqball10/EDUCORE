using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class soalmanager : MonoBehaviour
{
    public GameObject[] peti;
    public Player player;
    public TMP_Text skor_T, terjawab_T;
    private float TimerSoal;
    private float MaxTimer;
    
    public Color warnatombolbenar, warnatombolsalah;

    int skor = 0;
    int soalterjawab = 0;

    public string[] kuncijawaban;

    // mencari soal yang sedang aktif
    int GetNomorSoal()
    {
        int a = 0;

        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf)
            {
                a = i;
            }
        }

        return a;
    }

    public void jawab(GameObject tombol)
    {
        // matikan semua tombol jawaban
       if (tombol.name == kuncijawaban[GetNomorSoal()])
{
    

    tombol.GetComponent<Image>().color = Color.blue;

    skor += 20;
    soalterjawab++;

    Destroy(peti[GetNomorSoal()]);
}
else
{
    tombol.GetComponent<Image>().color = Color.red;
    player.health -= 25;
}
if(player.health <= 0)
        {
            Die();
        }

        

        StartCoroutine(tutupsoal());
    }

    IEnumerator tutupsoal()
    {
        yield return new WaitForSeconds(0.5f);

        transform.GetChild(GetNomorSoal()).gameObject.SetActive(false);
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameoverMenu");
    }

    

    void Update()
    {
        skor_T.text = "Skor : " + skor;
        terjawab_T.text = "Soal : " + soalterjawab + " / 5";
    }
}