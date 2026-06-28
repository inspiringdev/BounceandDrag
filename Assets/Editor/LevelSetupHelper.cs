/*
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class LevelSetupHelper : MonoBehaviour
{
    [MenuItem("Tools/Setup All 50 Levels")]
    public static void SetupAllLevels()
    {
        System.IO.Directory.CreateDirectory("Assets/Resources/Levels");
        
        for (int i = 1; i <= 50; i++)
        {
            CreateLevel(i);
        }
        
        AssetDatabase.Refresh();
        Debug.Log("✓ All 50 levels (Easy/Moderate/Hard) created successfully!");
    }
    
    static void CreateLevel(int levelNum)
    {
        LevelData data = ScriptableObject.CreateInstance<LevelData>();
        data.levelNumber = levelNum;
        data.levelName = $"Level {levelNum:D2}";
        
        // Define Tiers: 1-20 Easy, 21-40 Moderate, 41-50 Hard
        string tier;
        float difficultyValue; // 0.0 (Easy) to 1.0 (Hard)

        if (levelNum <= 20) {
            tier = "Easy";
            difficultyValue = (levelNum - 1) / 19f;
        } else if (levelNum <= 40) {
            tier = "Moderate";
            difficultyValue = (levelNum - 21) / 19f;
        } else {
            tier = "Hard";
            difficultyValue = (levelNum - 41) / 9f;
        }

        // Apply Scaled Stats
        data.totalPlatforms = Mathf.RoundToInt(Mathf.Lerp(25, 50, difficultyValue));
        data.platformSpacing = Mathf.Lerp(2.5f, 1.2f, difficultyValue);
        data.dragSensitivity = Mathf.Lerp(1.2f, 2.5f, difficultyValue);
        
        // Set hazard chance based on tier
        float hazardChance = (tier == "Easy") ? 0.2f : (tier == "Moderate" ? 0.45f : 0.7f);
        
        // Create 6 platform groups per level for consistency
        data.platformGroups = new PlatformGroup[6];
        for (int g = 0; g < 6; g++)
        {
            bool isHazard = Random.value < hazardChance;
            data.platformGroups[g] = new PlatformGroup
            {
                count = data.totalPlatforms / 6,
                color = isHazard ? data.hazardColor : data.safeColor,
                isHazard = isHazard,
                rotation = g * 60f
            };
        }
        
        string path = $"Assets/Resources/Levels/Level_{levelNum:D2}.asset";
        AssetDatabase.CreateAsset(data, path);
    }
}
#endif
*/

//i wrote this to make auto make the levels but then i made them myself manually 
//if you want to use this script you need to tweak around the loop so that the levels
//start from 51 because that is where the last level ended


