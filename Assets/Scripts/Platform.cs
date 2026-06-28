using UnityEngine;

public class Platform : MonoBehaviour
{
    [SerializeField] private GameObject segmentA; // Safe Segment 
    [SerializeField] private GameObject segmentB; // Hazard Segment  
    public bool IsHazard = false;

    // Now accepts colors as requested
    public void SetupPlatform(float difficulty, Color safeColor, Color hazardColor)
    {
        float randomChance = Random.Range(0f, 100f);
        float hazardChance = difficulty * 50f; 

        if (randomChance < hazardChance)
        {
            // SET AS HAZARD
            segmentA.SetActive(false); 
            segmentB.SetActive(true);  
            IsHazard = true;
            
            // Apply color to the material
            segmentB.GetComponent<MeshRenderer>().material.color = hazardColor;
        }
        else
        {
            // SET AS SAFE
            segmentA.SetActive(true);  
            segmentB.SetActive(false); 
            IsHazard = false;
            
            // Apply color to the material
            segmentA.GetComponent<MeshRenderer>().material.color = safeColor;
        }
    }
}