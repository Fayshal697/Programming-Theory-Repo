using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject ctaPanel;
    [SerializeField] private GameObject mainMenuPanel;

    [Header("UI Elements")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI selectedCharText;

    private readonly string[] charNames = { "Sprinter (Fast)", "Jumper (Double Jump)", "Heavy (1 Shield)" };

    private void Start()
    {
        // Mulai dari CTA Panel
        ctaPanel.SetActive(true);
        mainMenuPanel.SetActive(false);

        UpdateHighScoreUI();
        SelectCharacter(0);
    }

    // Dipanggil oleh tombol di CTA Panel
    public void OpenMainMenu()
    {
        ctaPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // Dipanggil oleh 3 tombol pilih karakter (isi parameter 0, 1, atau 2 di Inspector)
    public void SelectCharacter(int index)
    {
        GameDataManager.Instance.SelectedCharacterIndex = index;
        selectedCharText.text = "Selected: " + charNames[index];
    }

    public void StartGame()
    {
        GameDataManager.Instance.PlayerName = nameInputField.text;
        SceneManager.LoadScene("1_GameScene");
    }

    private void UpdateHighScoreUI()
    {
        highScoreText.text = $"Highscore: {GameDataManager.Instance.HighScoreName} - {GameDataManager.Instance.HighScore}";
    }
}