using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI hiScoreText;
    public GameObject gameOverPanel; 
    public GameObject victoryPanel;

    [Header("Spawning Settings")]
    public GameObject enemyGridPrefab; 
    public Transform spawnPoint;   
    public int totalWavesToWin = 1; // Set to 1 for testing
    private int currentScore = 0;
    private int hiScore = 0;
    private bool _isGameOver = false;
    private int currentWaveCount = 0;

    void Start()
    {
        Time.timeScale = 1f;

        // Loads the high score
        hiScore = PlayerPrefs.GetInt("SpaceInvaders_HiScore", 0);
        
        // Hides the "game over" text at the start
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        Enemy.OnEnemyDied += OnEnemyDied;
        
        UpdateUI();
        SpawnNewWave();
    }

    void OnDestroy()
    {
        Enemy.OnEnemyDied -= OnEnemyDied;
    }

    void OnEnemyDied(float points)
    {
        if (_isGameOver) return;

        currentScore += (int)points;

        if (currentScore > hiScore)
        {
            hiScore = currentScore;
            PlayerPrefs.SetInt("SpaceInvaders_HiScore", hiScore);
        }

        UpdateUI();
        
        // Check if all enemies in the current grid are destroyed
        if (GameObject.FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length <= 1)
        {
            OnWaveCleared();
        }
    }

    public void OnWaveCleared()
    {
        currentWaveCount++;
        
        if (currentWaveCount >= totalWavesToWin)
        {
            if (victoryPanel != null) victoryPanel.SetActive(true);
            // Go to Credits after killing horde
            Debug.Log("Horde Defeated! You win.");
            _isGameOver = true; 
            
            FindObjectOfType<SceneLoader>().LoadCredits();
        }
        else
        {
            //  wait 1.5 seconds before spawning next one
            Invoke("SpawnNewWave", 1.5f);
        }
    }

    void SpawnNewWave()
    {
        if (_isGameOver) return;

        Instantiate(enemyGridPrefab, spawnPoint.position, Quaternion.identity);
        Debug.Log("New wave spawned. Wave: " + currentWaveCount);
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = currentScore.ToString("D4");
        if (hiScoreText != null) hiScoreText.text = hiScore.ToString("D4");
    }

    public void TriggerGameOver()
    {
        if (_isGameOver) return;

        _isGameOver = true;

        // Show the game over UI
        if (gameOverPanel != null) gameOverPanel.SetActive(true); 

        // Instead of freezing immediately, we wait 2 seconds for the animation
        Invoke("DelayedGameOver", 2.0f);
        
        Debug.Log("Game Over initiated, waiting for animation...");
    }

    // New helper method to handle the actual freeze and scene swap
    private void DelayedGameOver()
    {
        // freeze game
        Time.timeScale = 0f; 

        // go to credits after dying
        SceneLoader sl = FindObjectOfType<SceneLoader>();
        if (sl != null)
        {
            sl.LoadCredits();
        }
        else
        {
            Debug.LogError("SceneLoader not found in the scene.");
        }
        
        Debug.Log("Game Over");
    }
}