using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float stepSize = 0.5f; 
    public float dropAmount = 0.5f; 
    public float timeBetweenSteps = 0.5f; 
    public float gameOverYThreshold = -4.5f; 
    private float _timer;
    private Vector3 _direction = Vector2.right;
    private Camera _mainCamera;

    void Start()
    {
        _mainCamera = Camera.main;
        Enemy.OnEnemyDied += IncreaseSpeed;
    }

    void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= timeBetweenSteps)
        {
            MoveGrid();
            _timer = 0;
        }
    }

    void MoveGrid()
    {
        // discrete steps taken
        transform.position += _direction * stepSize;

        // check for the right level for game over
        if (transform.position.y <= gameOverYThreshold) 
        {
            FindObjectOfType<GameManager>().TriggerGameOver();
            return;
        }

        // checks if any enemy in the group hit the edge
        bool hitEdge = false;
        foreach (Transform enemy in transform)
        {
            if (!enemy.gameObject.activeInHierarchy) continue;

            Vector3 screenPos = _mainCamera.WorldToScreenPoint(enemy.position);

            if ((_direction == Vector3.right && screenPos.x >= Screen.width - 50) ||
                (_direction == Vector3.left && screenPos.x <= 50))
            {
                hitEdge = true;
                break; 
            }
        }

        // if edge is hit, change direction and drop down
        if (hitEdge)
        {
            ChangeDirection();
        }
    }

    void ChangeDirection()
    {
        _direction = -_direction;
        transform.position += Vector3.down * dropAmount;
    }

    void OnDestroy()
    {
        Enemy.OnEnemyDied -= IncreaseSpeed;
    }

    void IncreaseSpeed(float points)
    {
        timeBetweenSteps -= 0.01f; 
        timeBetweenSteps = Mathf.Max(timeBetweenSteps, 0.05f);
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(-10, gameOverYThreshold, 0), new Vector3(10, gameOverYThreshold, 0));
    }
}