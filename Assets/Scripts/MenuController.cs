using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject mainMenuPanel;

    [Header("Title Screen UI")]
    [SerializeField] private TMP_InputField nameInputField;

    [Header("Main Menu UI")]
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI selectedCharText;

    private readonly string[] charNames = { "Sprinter (Fast)", "Jumper (Double Jump)", "Heavy (1 Shield)" };

    private void Start()
    {
        titlePanel.SetActive(true);
        mainMenuPanel.SetActive(false);

        // Jika kembali dari Game, isi otomatis input field dengan nama terakhir
        if (GameDataManager.Instance != null && !string.IsNullOrEmpty(GameDataManager.Instance.PlayerName))
        {
            nameInputField.text = GameDataManager.Instance.PlayerName;
        }
    }

    // Dipanggil oleh tombol "Continue" di TitlePanel
    public void SubmitNameAndOpenMenu()
    {
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.PlayerName = nameInputField.text;
        }

        titlePanel.SetActive(false);
        mainMenuPanel.SetActive(true);

        UpdateMenuUI();
        SelectCharacter(GameDataManager.Instance != null ? GameDataManager.Instance.SelectedCharacterIndex : 0);
    }

    // Dipanggil jika pemain ingin kembali mengubah nama
    public void BackToTitle()
    {
        mainMenuPanel.SetActive(false);
        titlePanel.SetActive(true);
    }

    public void SelectCharacter(int index)
    {
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.SelectedCharacterIndex = index;
        }
        selectedCharText.text = $"Selected: {charNames[index]}";
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Gameplay");
    }

    private void UpdateMenuUI()
    {
        if (GameDataManager.Instance != null)
        {
            playerNameText.text = $"Player: {GameDataManager.Instance.PlayerName}";
            highScoreText.text = $"Highscore: {GameDataManager.Instance.HighScoreName} - {GameDataManager.Instance.HighScore}";
        }
    }
}