using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gerenciador principal do jogo usando padrão Singleton
/// Controla estado do jogo, pontuação e transições de cena
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Estado do Jogo")]
    [SerializeField] private bool isPaused = false;
    
    [Header("Pontuação")]
    [SerializeField] private int score = 0;
    [SerializeField] private int highScore = 0;
    
    [Header("Configurações")]
    [SerializeField] private bool loadHighScoreOnStart = true;
    
    // Eventos
    public delegate void OnScoreChanged(int newScore);
    public event OnScoreChanged ScoreChanged;
    
    public delegate void OnGameStateChanged(bool paused);
    public event OnGameStateChanged GameStateChanged;
    
    void Awake()
    {
        // Implementação do Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        if (loadHighScoreOnStart)
        {
            LoadHighScore();
        }
    }
    
    void Update()
    {
        // Pausa com ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }
    
    #region Pontuação
    
    public void AddScore(int points)
    {
        score += points;
        ScoreChanged?.Invoke(score);
        
        if (score > highScore)
        {
            highScore = score;
            SaveHighScore();
        }
    }
    
    public void ResetScore()
    {
        score = 0;
        ScoreChanged?.Invoke(score);
    }
    
    public int GetScore()
    {
        return score;
    }
    
    public int GetHighScore()
    {
        return highScore;
    }
    
    private void SaveHighScore()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
    }
    
    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }
    
    #endregion
    
    #region Estado do Jogo
    
    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        GameStateChanged?.Invoke(isPaused);
        
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }
    
    public void PauseGame()
    {
        if (!isPaused)
        {
            TogglePause();
        }
    }
    
    public void ResumeGame()
    {
        if (isPaused)
        {
            TogglePause();
        }
    }
    
    public bool IsPaused()
    {
        return isPaused;
    }
    
    #endregion
    
    #region Gerenciamento de Cenas
    
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
    
    public void LoadScene(int sceneIndex)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneIndex);
    }
    
    public void ReloadCurrentScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public void LoadNextScene()
    {
        Time.timeScale = 1f;
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.LogWarning("Não há próxima cena disponível!");
        }
    }
    
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    #endregion
}
