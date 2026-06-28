using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages scene transitions and game flow.
/// Handles navigation between Dashboard, Levels, and back to Dashboard.
/// </summary>
public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance { get; private set; }

    // Scene names
    public const string DASHBOARD_SCENE = "Dashboard";
    public const string LEVEL_1_SCENE = "Level1";
    public const string LEVEL_2_SCENE = "Level2";
    public const string LEVEL_3_SCENE = "Level3";
    public const string DRAG_MODE_SCENE = "DragModeScene";
    public const string BOUNCE_MODE_SCENE = "Level1";

    // Level progression
    private int currentLevel = 1;
    private bool levelCompleted = false;

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Load the Dashboard scene
    /// </summary>
    public void LoadDashboard()
    {
        currentLevel = 1;
        levelCompleted = false;
        SceneManager.LoadScene(DASHBOARD_SCENE);
    }

    /// <summary>
    /// Start the game by loading Level 1
    /// </summary>
    public void StartGame()
    {
        currentLevel = 1;
        LoadLevel(1);
    }

    /// <summary>
    /// Load a specific level by number (1, 2, 3)
    /// </summary>
    public void LoadLevel(int levelNumber)
    {
        if (levelNumber < 1 || levelNumber > 3)
        {
            Debug.LogError("Invalid level number. Must be between 1 and 3.");
            return;
        }

        currentLevel = levelNumber;
        levelCompleted = false;

        string sceneName = levelNumber switch
        {
            1 => LEVEL_1_SCENE,
            2 => LEVEL_2_SCENE,
            3 => LEVEL_3_SCENE,
            _ => DASHBOARD_SCENE
        };

        LoadScene(sceneName);
    }

    /// <summary>
    /// Load any scene by name (for DragMode, BounceMode, etc.)
    /// </summary>
    public static void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("Scene name cannot be empty!");
            return;
        }

        Debug.Log($"Loading scene: {sceneName}");
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// Load Bounce Mode (if it exists)
    /// </summary>
    public void LoadBounceMode()
    {
        currentLevel = 1;
        levelCompleted = false;
        LoadScene(BOUNCE_MODE_SCENE);
    }

    /// <summary>
    /// Load Drag Mode
    /// </summary>
    public void LoadDragMode()
    {
        DragGameManager.CurrentLevel = 1;  // Start at Level 1
        LoadScene(DRAG_MODE_SCENE);
    }

    /// <summary>
    /// Call this when a level is completed
    /// </summary>
    public void LevelCompleted()
    {
        CountPoint cp = Object.FindAnyObjectByType<CountPoint>();
        if(cp != null) cp.SavePoints();
        levelCompleted = true;
        Debug.Log($"Level {currentLevel} Completed!");

        if (currentLevel < 3)
        {
            currentLevel++;
            LoadLevel(currentLevel);
        }
        else
        {
            Debug.Log("Game Finished! Returning to Dashboard.");
            currentLevel = 1;
            LoadDashboard();
        }
    }

    /// <summary>
    /// Retry current level
    /// </summary>
    public void RetryLevel()
    {
        LoadLevel(currentLevel);
    }

    /// <summary>
    /// Get current level number
    /// </summary>
    public int GetCurrentLevel()
    {
        return currentLevel;
    }

    /// <summary>
    /// Check if current level is completed
    /// </summary>
    public bool IsLevelCompleted()
    {
        return levelCompleted;
    }
}