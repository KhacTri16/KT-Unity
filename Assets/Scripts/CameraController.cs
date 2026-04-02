using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target; // Đối tượng mà camera sẽ theo dõi (Player)
    public float smoothSpeed = 0.125f; // Tốc độ di chuyển mượt mà của camera
    public Vector3 offset; // Khoảng cách cố định giữa player và camera
    public float minX, maxX, minY, maxY; // Giới hạn của camera

    void LateUpdate()
    {
        // Kiểm tra nếu target (player) chưa được gán, tìm kiếm player trong scene
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
            return;
        }

        // Tính toán vị trí mong muốn của camera dựa trên vị trí của player và offset
        Vector3 desiredPosition = target.position + offset;

        // Giới hạn vị trí của camera để nó không ra ngoài biên giới
        float clampedX = Mathf.Clamp(desiredPosition.x, minX, maxX);
        float clampedY = Mathf.Clamp(desiredPosition.y, minY, maxY);

        // Di chuyển camera một cách mượt mà từ vị trí hiện tại tới vị trí mong muốn đã giới hạn
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, new Vector3(clampedX, clampedY, desiredPosition.z), smoothSpeed);

        // Cập nhật vị trí của camera
        transform.position = smoothedPosition;
    }
}