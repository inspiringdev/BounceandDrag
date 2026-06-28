using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Advanced UI Manager for level scenes
/// Displays level progress, pause menu, and level info
/// </summary>
public class AdvancedLevelUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelProgressText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Button pauseButton;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button quitToMenuButton;

    private float levelStartTime;
    private bool isPaused = false;
    private float pausedTime = 0f;

    private void Start()
    {
        levelStartTime = Time.time;

        // Get current level from GameSceneManager
        int currentLevel = GameSceneManager.Instance.GetCurrentLevel();
        
        if (levelProgressText != null)
        {
            levelProgressText.text = $"Level {currentLevel} of 3";
        }

        // Setup pause button
        if (pauseButton != null)
            pauseButton.onClick.AddListener(OnPauseClicked);

        if (resumeButton != null)
            resumeButton.onClick.AddListener(OnResumeClicked);

        if (quitToMenuButton != null)
            quitToMenuButton.onClick.AddListener(OnQuitToMenuClicked);

        // Hide pause panel initially
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (!isPaused)
        {
            // Update timer
            float elapsedTime = Time.time - levelStartTime - pausedTime;
            int minutes = (int)(elapsedTime / 60f);
            int seconds = (int)(elapsedTime % 60f);

            if (timerText != null)
            {
                timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
            }
        }

        // Allow pause with ESC key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                OnResumeClicked();
            else
                OnPauseClicked();
        }
    }

    private void OnPauseClicked()
    {
        isPaused = true;
        Time.timeScale = 0f; // Pause the game
        
        if (pausePanel != null)
            pausePanel.SetActive(true);

        Debug.Log("Game Paused");
    }

    private void OnResumeClicked()
    {
        isPaused = false;
        pausedTime += Time.realtimeSinceStartup; // Track pause duration
        Time.timeScale = 1f; // Resume the game

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Debug.Log("Game Resumed");
    }

    private void OnQuitToMenuClicked()
    {
        Time.timeScale = 1f; // Make sure time is running
        GameSceneManager.Instance.LoadDashboard();
    }

    private void OnDestroy()
    {
        // Cleanup
        if (pauseButton != null)
            pauseButton.onClick.RemoveListener(OnPauseClicked);

        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(OnResumeClicked);

        if (quitToMenuButton != null)
            quitToMenuButton.onClick.RemoveListener(OnQuitToMenuClicked);

        // Ensure time is running when leaving
        Time.timeScale = 1f;
    }
}
