using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target; // The target (Player) that the camera will follow
    public float smoothSpeed = 0.125f; // Smooth movement speed of the camera
    public Vector3 offset; // Offset from the player
    public float minX, maxX, minY, maxY; // Boundaries for the camera

    void LateUpdate()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
            return;
        }

        Vector3 desiredPosition = target.position + offset;

        // Clamp the camera position to the map boundaries
        float clampedX = Mathf.Clamp(desiredPosition.x, minX, maxX);
        float clampedY = Mathf.Clamp(desiredPosition.y, minY, maxY);

        // Apply the clamped position with smooth movement
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, new Vector3(clampedX, clampedY, desiredPosition.z), smoothSpeed);
        transform.position = smoothedPosition;
    }
}