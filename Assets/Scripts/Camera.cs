using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;          // The player
    public float smoothSpeed = 0.125f; // Camera smoothness
    public Vector3 offset;             // Offset from the player

    void LateUpdate()
    {
        if (target == null) return;

        transform.position = new Vector3(target.position.x + offset.x,
                                             target.position.y + offset.y,
                                             transform.position.z);
    }
}