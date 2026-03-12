using UnityEngine;

public class UFOScript : MonoBehaviour
{
    public float speed = 5f;
    public float escapeX = 12f;

    void Update()
    {
        // move certain direction spawned
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        // once off screen its deleted
        if (Mathf.Abs(transform.position.x) > escapeX)
        {
            Destroy(gameObject);
        }
    }
}