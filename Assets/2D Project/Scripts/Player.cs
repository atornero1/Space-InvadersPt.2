using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform shootOffsetTransform;
    
    public AudioClip shootSound;
    public AudioClip deathSound;
    
    private Animator anim; 

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            GameObject shot = Instantiate(bulletPrefab, shootOffsetTransform.position, Quaternion.identity);
            Debug.Log("Bang!");

            if (shootSound != null)
            {
                AudioSource.PlayClipAtPoint(shootSound, transform.position);
            }

            Destroy(shot, 3f);

            // Trigger shoot animation
            if (anim != null) {
                anim.SetTrigger("Shot Trigger");
            }
        }
    }

    public void Die()
    {
        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }

        if (anim != null) {
            anim.SetTrigger("onDeath"); 
        }

        this.enabled = false; 
        
        GetComponent<Collider2D>().enabled = false;

        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null) {
            gm.TriggerGameOver();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Die();
        }
    }
}