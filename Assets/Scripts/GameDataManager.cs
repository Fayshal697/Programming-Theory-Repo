using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    // Backing fields (private)
    private string _playerName = "Player";
    private int _highScore = 0;
    private string _highScoreName = "None";

    // Encapsulation: Property dengan validasi
    public string PlayerName
    {
        get => _playerName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                _playerName = "Guest";
            else if (value.Length > 10)
                _playerName = value.Substring(0, 10);
            else
                _playerName = value;
        }
    }

    public int HighScore
    {
        get => _highScore;
        private set => _highScore = Mathf.Max(0, value); // Tidak boleh negatif
    }

    public string HighScoreName => _highScoreName;

    // 0 = Sprinter, 1 = Jumper, 2 = HeavyTank
    public int SelectedCharacterIndex { get; set; } = 0;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadData();
    }

    // Abstraction
    public void TrySetHighScore(int newScore)
    {
        if (newScore > _highScore)
        {
            HighScore = newScore;
            _highScoreName = _playerName;
            SaveData();
        }
    }

    private void SaveData()
    {
        PlayerPrefs.SetInt("HighScore", _highScore);
        PlayerPrefs.SetString("HighScoreName", _highScoreName);
        PlayerPrefs.Save();
    }

    private void LoadData()
    {
        _highScore = PlayerPrefs.GetInt("HighScore", 0);
        _highScoreName = PlayerPrefs.GetString("HighScoreName", "None");
    }
}