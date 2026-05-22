using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{
    public int health = 100;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    public AudioClip jumpClip;
    public AudioClip hurtClip;

    private Rigidbody2D rb;
    private bool isGrounded;
    public Image HealthImage;
    private Animator animator;
    public SpriteRenderer spriteRenderer;
    public AudioSource audioSource;
    public int extraJumpsValue = 1;
    private int extraJumps;
    public GameObject soal1, soal2, soal3, soal4, soal5;

    public int terjawab, score;
    public GameObject finishPanel;

    void Start()
    {
       rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        extraJumps = extraJumpsValue;
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");

        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        if (isGrounded)
        {
            extraJumps = extraJumpsValue;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
           
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                PlaySFX(jumpClip);
            
        }
        SetAnimation(moveInput);
        HealthImage.fillAmount = health / 100f;
    }
    private void FixedUpdate()
    {
      //  isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void SetAnimation(float moveInput)
    {
            if(moveInput == 0)
            {
                animator.SetBool("IsRunning", false);
            }
            else
            {
                animator.SetBool("IsRunning", true);
            }
        

            
          if(rb.velocity.y > 0)
                {
                    animator.SetBool("IsJump", true);
                }
            else
            {
                animator.SetBool("IsJump", false);
            }

            if (moveInput < 0){
                spriteRenderer.flipX = true;
            } else if (moveInput> 0f)
            {
                spriteRenderer.flipX = false;
            }
           
            
            }
            

        private void OnCollisionEnter2D(Collision2D collision)
        {
             if(collision.gameObject.tag == "peti1")
        {
            soal1.SetActive(true);

           
            

        }

            if(collision.gameObject.tag == "peti2")
        {
            soal2.SetActive(true);
        
            
           
        }
        if(collision.gameObject.tag == "peti3")
        {
            soal3.SetActive(true);
        
            
           
        }
        if(collision.gameObject.tag == "peti4")
        {
            soal4.SetActive(true);
        
        
           
        }
        if(collision.gameObject.tag == "peti5")
        {
            soal5.SetActive(true);
        
            
           
        }
            if(collision.gameObject.tag =="Damage")
        {   
            PlaySFX(hurtClip);
            health -= 25;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            StartCoroutine(BLinkRed());

            if(health <= 0)
            {
                Die();
            }
        }
        
    if(collision.gameObject.tag =="menang")
    {
        if(score >= 100 && terjawab >= 5)
        {
            SceneManager.LoadScene("FinishMenu");
 
        }
        else
        {
            Debug.Log("Selesaikan semua soal dulu");
        }
    }
    }
   

    private IEnumerator BLinkRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color =Color.white;
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameoverMenu");
    }

    private void PlaySFX(AudioClip audioClip)
    {
        audioSource.clip = audioClip;
        audioSource.Play();
    }
}

