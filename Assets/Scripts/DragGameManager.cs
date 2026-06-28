using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DragGameManager : MonoBehaviour
{
    public static int CurrentLevel = 1;
    public static int SavedScore = 0; // The cumulative score from ALL PREVIOUS levels
    
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject nextLevelButton;
    
    [SerializeField] private LevelGenerator levelGenerator;
    [SerializeField] private DragBallController ballController;
    
    private int currentLevelScore = 0; // Points earned ONLY in the current scene
    
    void Start()
    {
        // 1. Reset ONLY the temporary score for this attempt.
        currentLevelScore = 0; 
        
        scoreText.gameObject.SetActive(true);
        levelText.gameObject.SetActive(true);
        
        levelText.text = $"LEVEL {CurrentLevel}";
        
        // 2. Display the PREVIOUS total (SavedScore) + 0 for this run.
        UpdateScoreUI(); 
        
        LoadLevel(CurrentLevel);
    }

    void LoadLevel(int levelNumber)
    {
        LevelData data = Resources.Load<LevelData>($"Levels/Level_{levelNumber:D2}");
    
        if (data != null)
        {
            levelGenerator.SetLevelData(data); 
            levelGenerator.GenerateLevel(); 
            ballController.SetDifficultySpeed(levelNumber);
            ballController.MoveToTop();
        }
        else
        {
            Debug.LogError($"Level_{levelNumber:D2} not found!");
        }
    }
    
    public void AddScore(int points)
    {
        // Add to temporary, display the total.
        currentLevelScore += points;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        // Total = Score from before this level + what we earned in THIS level
        int totalDisplay = SavedScore + currentLevelScore;
        scoreText.text = $"SCORE: {totalDisplay}";
    }
    
    public void ShowLevelComplete()
    {
        scoreText.gameObject.SetActive(false);
        levelText.gameObject.SetActive(false);
        
        // 3. THIS IS THE KEY: We only add to SavedScore here!
        // Because we don't call this on 'Retry', your previous score stays safe.
        SavedScore += currentLevelScore;
        
        levelCompletePanel.SetActive(true);
        levelCompletePanel.GetComponentInChildren<TextMeshProUGUI>().text = 
            $"LEVEL {CurrentLevel} COMPLETE!\nScore: {SavedScore}";
            
        if (nextLevelButton != null)
        {
            nextLevelButton.SetActive(CurrentLevel < 50); 
        }
    }
    
    public void RetryLevel()
    {
        // Just reload the scene. 
        // SavedScore is ignored, currentLevelScore resets to 0 in Start().
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void NextLevel()
    {
        if (CurrentLevel < 50) 
        {
            CurrentLevel++;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            CurrentLevel = 1; 
            SavedScore = 0; 
            SceneManager.LoadScene("Dashboard");
        }
    }
    public void ShowGameOver()
    {
        scoreText.gameObject.SetActive(false);
        levelText.gameObject.SetActive(false);
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
    public void BackToDashboard()
    {
        CurrentLevel = 1; 
        SavedScore = 0; 
        SceneManager.LoadScene("Dashboard");
    }
}