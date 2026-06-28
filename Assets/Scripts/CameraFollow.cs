using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target; // The Ball
    [SerializeField] private float smoothSpeed = 10f;
    
    private float initialYOffset;

    void Start()
    {
        if (target != null)
        {
            // Calculate exactly how high the camera is above the ball when the game starts
            initialYOffset = transform.position.y - target.position.y;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // We ONLY want to follow the ball's Y (Up/Down) movement. 
        // We keep the camera's original X and Z so it doesn't spin around!
        float targetY = target.position.y + initialYOffset;
        
        Vector3 targetPosition = new Vector3(transform.position.x, targetY, transform.position.z);
        
        // Smoothly glide the camera down
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}