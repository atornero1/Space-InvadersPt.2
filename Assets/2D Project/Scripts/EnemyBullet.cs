using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        // bullet to mvoe downwards
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        // destroys once off screen
        if (transform.position.y < -10) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // when player is hit bullet destroyed
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Hit!");

            Player playerScript = other.GetComponent<Player>();
            if (playerScript != null)
            {
                playerScript.Die();
            }

            Destroy(gameObject); 
        }
        
        // if barricade is hit also shrinks it
        if (other.gameObject.layer == LayerMask.NameToLayer("Barricade"))
        {
            Destroy(gameObject);
        }
    }
}