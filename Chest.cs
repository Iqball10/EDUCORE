using System.Runtime.CompilerServices;
using UnityEngine;

public class Chest : MonoBehaviour
{
    public Animator animator;
    private bool isOpened = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OpenChest();
        }
    }
    public void OpenChest()
    {
        if (!isOpened)  
        {
            isOpened = true;
            animator.SetBool("Open", true );
        }

       
    }
public void CloseChest()
{
    if (isOpened)
    {
        isOpened = false;
        animator.SetBool("Open", false);
    }
}

}