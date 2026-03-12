using UnityEngine;

public class Enemy : MonoBehaviour
{   
    public AudioClip ticClip;
    public AudioClip tacClip;
    public AudioClip explosionSound;
    public AudioClip shootingSound;
    public float scoreValue = 10f; 
    
    public delegate void EnemyDiedFunc(float points);
    public static event EnemyDiedFunc OnEnemyDied;

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Call this whenever the Enemy fires a bullet
    public void PlayShootSound()
    {
        if (shootingSound != null)
        {
            AudioSource.PlayClipAtPoint(shootingSound, transform.position);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Bullet"))
        {
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);
            }

            if (anim != null)
            {
                anim.SetTrigger("onDeath"); 
            }

            GetComponent<Collider2D>().enabled = false;
            Destroy(collision.gameObject); 
            OnEnemyDied?.Invoke(scoreValue);
            Destroy(gameObject, 0.5f); 
        }
    }

    public void PlayTicSound() { GetComponent<AudioSource>().PlayOneShot(ticClip); }
    public void PlayTacSound() { GetComponent<AudioSource>().PlayOneShot(tacClip); }
}