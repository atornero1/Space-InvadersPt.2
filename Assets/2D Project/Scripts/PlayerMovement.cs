using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float screenBoundary = 8f; 

    void Update()
    {
        float moveInput = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            moveInput = -1f;
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            moveInput = 1f;
        
        // make sure player is on screen
        Vector3 newPosition = transform.position + Vector3.right * moveInput * speed * Time.deltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, -screenBoundary, screenBoundary);
        transform.position = newPosition;
    }

    // detects getting hit by enemy
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("EnemyBullet"))
        {
            Destroy(other.gameObject); // destroy bullet
            
            // prompts game over screen
            FindObjectOfType<GameManager>().TriggerGameOver();
            
            Destroy(gameObject); // destroy player
        }
    }
}