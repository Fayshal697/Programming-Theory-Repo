using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }
    public bool IsGameOver { get; private set; } = false;

    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] playerPrefabs; // Urutan: 0=Sprinter, 1=Jumper, 2=Heavy
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private float spawnInterval = 1.5f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    private float score = 0f;
    private float spawnTimer = 0f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SpawnSelectedPlayer();
        gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (IsGameOver) return;

        UpdateScore();
        HandleObstacleSpawning();
    }

    private void SpawnSelectedPlayer()
    {
        int index = GameDataManager.Instance != null ? GameDataManager.Instance.SelectedCharacterIndex : 0;
        Instantiate(playerPrefabs[index], spawnPoint.position, Quaternion.identity);
    }

    private void UpdateScore()
    {
        score += Time.deltaTime * 10f;
        scoreText.text = $"Score: {Mathf.FloorToInt(score)}";
    }

    private void HandleObstacleSpawning()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            // Variasi tinggi rintangan sederhana (kaktus pendek/tinggi)
            float randomHeight = Random.Range(0.8f, 1.8f);
            Vector3 spawnPos = new Vector3(15f, randomHeight / 2f, 0f);
            
            GameObject obs = Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
            obs.transform.localScale = new Vector3(1f, randomHeight, 1f);

            // Acak jeda spawn berikutnya (antara 1.0 - 2.2 detik)
            spawnInterval = Random.Range(1.0f, 2.2f);
        }
    }

    public void TriggerGameOver()
    {
        IsGameOver = true;
        int finalScore = Mathf.FloorToInt(score);

        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.TrySetHighScore(finalScore);
            finalScoreText.text =
                $"Player: {GameDataManager.Instance.PlayerName}\n" +
                $"Current Score: {finalScore}\n" +
                $"Highscore: {GameDataManager.Instance.HighScoreName} - {GameDataManager.Instance.HighScore}";
        }
        else
        {
            finalScoreText.text =
                $"Player: Guest\n" +
                $"Current Score: {finalScore}\n" +
                $"Highscore: (Jalankan dari Menu)";
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame() => SceneManager.LoadScene("Gameplay");
    public void BackToMenu() => SceneManager.LoadScene("Menu");
}