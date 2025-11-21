using UnityEngine;

public class Teleporter : MonoBehaviour
{
    // Assign the TeleportTarget GameObject here in the Inspector
    public Transform destination;
    public FloodScaleController floodScaleController;

    // Unity function called when another object enters the trigger area
    private void OnTriggerEnter2D(Collider2D other) // Use Collider for 3D
    {
        // 1. Check if the colliding object is the player
        // Ensure your player GameObject has the "Player" tag set in its Inspector
        if (other.CompareTag("Player"))
        {
           
            other.transform.position = new Vector2(destination.position.x, destination.position.y);

            if (floodScaleController != null)
                floodScaleController.StartFastFlood();
        }
    }
}