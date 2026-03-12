using UnityEngine;

public class Barricade : MonoBehaviour
{
    public int health = 4;
    private Vector3 _originalScale;

    void Start()
    {
        _originalScale = transform.localScale;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckHit(collision.gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        CheckHit(other.gameObject);
    }

    void CheckHit(GameObject go)
    {
        if (go.layer == LayerMask.NameToLayer("Bullet") || 
            go.layer == LayerMask.NameToLayer("EnemyBullet"))
        {
            Destroy(go); // destroys bullet
            TakeDamage(); // calls function to shrink 
        }
    }

    void TakeDamage()
    {
        health--;
        // Shrinks visually
        transform.localScale = _originalScale * (health / 4f);

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}