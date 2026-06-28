using UnityEngine;

[System.Serializable]
public class PlatformGroup
{
    public int count;           // How many platforms in this group
    public Color color;         // What color are they
    public bool isHazard;       // Are they red (lethal)?
    public float rotation;      // Rotation angle of this group
}

[CreateAssetMenu(fileName = "NewLevelData", menuName = "LevelData")]
public class LevelData : ScriptableObject
{
    [Header("Level Info")]
    public int levelNumber;
    public string levelName;
    
    [Header("Difficulty")]
    public int totalPlatforms = 30;
    public float platformSpacing = 2f;           // Distance between platforms (Y-axis)
    public float cylinderRadius = 3f;            // How wide the helix is
    public float cylinderHeight = 100f;          // Total height of the level
    
    [Header("Gameplay")]
    public float dragSensitivity = 1f;           // How fast the ball rotates when dragging
    public float ballGravity = 20f;              // How fast the ball falls
    public float ballSpeed = 0.5f;               // Multiplier for downward speed
    
    [Header("Level Design")]
    public PlatformGroup[] platformGroups;       // Define groups of platforms
    public Color safeColor = Color.green;        // Safe platform color
    public Color hazardColor = Color.red;        // Hazard platform color
    
    [Header("Visual")]
    public Material platformMaterial;
    public Material cylinderMaterial;
    public Color backgroundColor = Color.yellow;
}