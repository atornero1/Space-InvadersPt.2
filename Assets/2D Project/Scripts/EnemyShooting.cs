using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public GameObject enemyBulletPrefab;
    public float fireRate = 1.5f;
    private float _timer;

    void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= fireRate)
        {
            FireRandomBullet();
            _timer = 0;
        }
    }

    void FireRandomBullet()
{
    // Grabs all enemies alive for the random bullet
    Enemy[] allEnemies = GetComponentsInChildren<Enemy>();

    if (allEnemies.Length > 0)
    {
        // Pick a random enemy from the list
        int randomIndex = Random.Range(0, allEnemies.Length);
        
        // We store the specific Enemy script in a variable named shooterEnemy
        Enemy shooterEnemy = allEnemies[randomIndex]; 
        Transform shooter = shooterEnemy.transform;

        // Spawn the bullet at that enemy's position
        Instantiate(enemyBulletPrefab, shooter.position, Quaternion.identity);

        // Call the sound function from that specific enemy
        shooterEnemy.PlayShootSound();
    }
}
}