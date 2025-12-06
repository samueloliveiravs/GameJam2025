using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Countdown,
    Playing,
    GameOver,
    Paused,
    Victory
}


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Referências de Jogo")]
    [SerializeField] private Transform player;
    [SerializeField] private PlatformSpawner platformSpawner;

    [Header("UI In-Game")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    [Header("Cenas")]
    [Tooltip("Nome da cena do menu principal (tem que estar no Build Settings).")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public GameState CurrentState { get; private set; } = GameState.Playing;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Se você quiser que o GameManager exista só na cena do jogo, pode comentar isso:
        // DontDestroyOnLoad(gameObject);

        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (player == null)
            Debug.LogWarning("GameManager: Player não atribuído.");

        if (platformSpawner == null)
            Debug.LogWarning("GameManager: PlatformSpawner não atribuído.");

        if (pausePanel != null)  pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);

        CurrentState = GameState.Countdown;
        Time.timeScale = 0f;
    }

    // ---------------- ESTADOS ----------------

    public void StartRace()
    {
        if (CurrentState != GameState.Countdown)
            return;

        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
    }

    public void SetGameOver()
    {
        if (CurrentState == GameState.GameOver || CurrentState == GameState.Victory)
            return;

        CurrentState = GameState.GameOver;
        Time.timeScale = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Debug.Log("GAME OVER!");
    }

    public void SetVictory()
    {
        if (CurrentState == GameState.GameOver || CurrentState == GameState.Victory)
            return;

        CurrentState = GameState.Victory;
        Time.timeScale = 0f;

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        Debug.Log("VITÓRIA!");
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.Paused;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused) return;

        CurrentState = GameState.Playing;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    // ---------------- CONTROLE DE CENA / BOTÕES ----------------

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Saindo do jogo...");
        Application.Quit();
    }
}
