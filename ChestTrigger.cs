using UnityEngine;

public class ChestTrigger : MonoBehaviour
{
    public Chest chest;
    private bool triggered;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;

        if (collision.CompareTag("Player"))
        {
            triggered = true;
            chest.OpenChest();
            gameObject.SetActive(false); // biar gak ke-trigger lagi
        }
    }
}