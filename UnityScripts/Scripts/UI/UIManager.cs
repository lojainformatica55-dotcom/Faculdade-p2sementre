using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Gerenciador de interface do usuário
/// Controla painéis, textos e elementos de UI
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    [Header("Painéis")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    
    [Header("Textos de Gameplay")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    void Start()
    {
        // Inscrever-se nos eventos do GameManager se existir
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ScoreChanged += UpdateScoreDisplay;
            GameManager.Instance.GameStateChanged += OnGameStateChanged;
        }
        
        ShowMainMenu();
    }
    
    void OnDestroy()
    {
        // Desinscrever dos eventos
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ScoreChanged -= UpdateScoreDisplay;
            GameManager.Instance.GameStateChanged -= OnGameStateChanged;
        }
    }
    
    #region Gerenciamento de Painéis
    
    public void ShowMainMenu()
    {
        HideAllPanels();
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }
    
    public void ShowGameplay()
    {
        HideAllPanels();
        if (gameplayPanel != null) gameplayPanel.SetActive(true);
    }
    
    public void ShowPause()
    {
        if (pausePanel != null) pausePanel.SetActive(true);
    }
    
    public void HidePause()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }
    
    public void ShowGameOver()
    {
        HideAllPanels();
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        
        if (GameManager.Instance != null && highScoreText != null)
        {
            highScoreText.text = "Recorde: " + GameManager.Instance.GetHighScore();
        }
    }
    
    private void HideAllPanels()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }
    
    #endregion
    
    #region Atualização de Textos
    
    private void UpdateScoreDisplay(int newScore)
    {
        if (scoreText != null)
        {
            scoreText.text = "Pontos: " + newScore;
        }
    }
    
    public void UpdateTimerDisplay(float time)
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
    
    public void UpdateText(TextMeshProUGUI textElement, string newText)
    {
        if (textElement != null)
        {
            textElement.text = newText;
        }
    }
    
    #endregion
    
    #region Callbacks de Eventos
    
    private void OnGameStateChanged(bool isPaused)
    {
        if (isPaused)
        {
            ShowPause();
        }
        else
        {
            HidePause();
        }
    }
    
    #endregion
    
    #region Botões de UI
    
    public void OnPlayButton()
    {
        ShowGameplay();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetScore();
        }
    }
    
    public void OnResumeButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
        }
    }
    
    public void OnRestartButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReloadCurrentScene();
        }
    }
    
    public void OnMainMenuButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadScene(0); // Assumindo que o menu principal é a cena 0
        }
    }
    
    public void OnQuitButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
        }
    }
    
    #endregion
}
