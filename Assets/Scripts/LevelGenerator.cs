using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private LevelData levelData;
    [SerializeField] private GameObject platformPrefab; 
    [SerializeField] private Transform cylinderTransform; 

    private float currentY = 0f;

    /*void Start()
    {
        if (levelData != null) GenerateLevel();
    }
    */ 
    //not needed as we already have start function at another place
    
    public void SetLevelData(LevelData data)
    {
        this.levelData = data;
    }

    public void GenerateLevel()
    {
        Camera.main.backgroundColor = levelData.backgroundColor;
        // 1. Clear out old platforms
        foreach (Transform child in cylinderTransform)
        {
            if (child.gameObject.name.Contains("Platform"))
                Destroy(child.gameObject);
        }
    
        // 2. Start high up in the air using Total Platforms!
        // NOTE: If your variable is named slightly differently (like TotalPlatforms with a capital T), update it here!
        currentY = levelData.totalPlatforms * levelData.platformSpacing;
    
        // 3. Spawn exactly 25, 30, or 40 platforms based on your specific level data
        for (int i = 0; i < levelData.totalPlatforms; i++)
        {
            // Pick a group pattern from your list, looping back to the start if we run out
            PlatformGroup group = levelData.platformGroups[i % levelData.platformGroups.Length];
            SpawnPlatformGroup(group, i);
        }
    }

    void SpawnPlatformGroup(PlatformGroup group, int floorIndex)
    {
        currentY -= levelData.platformSpacing; 
            
        // 4. Create the classic Helix Spiral Staircase effect!
        // Each floor twists exactly 20 degrees further than the last one.
        float layerTwist = floorIndex * 20f; 
    
        int totalSegments = 36; 
    
        for (int i = 0; i < totalSegments; i++)
        {
            float angle = ((360f / totalSegments) * i) + layerTwist; 
    
            Vector3 spawnPos = new Vector3(0, currentY, 0);
            Quaternion rot = Quaternion.Euler(0, angle, 0);
    
            GameObject piece = Instantiate(platformPrefab, spawnPos, rot, cylinderTransform);
            piece.name = "Platform";
                        
            // Scale the hazard chance up as the player gets closer to the bottom
            float difficulty = (float)floorIndex / (float)levelData.totalPlatforms;
            // We are now passing the safe and hazard colors into the setup function!
            // Note: Make sure 'safeColor' and 'hazardColor' perfectly match the variable names in your LevelData script.
            piece.GetComponent<Platform>().SetupPlatform(difficulty, levelData.safeColor, levelData.hazardColor);
        }
    }
}