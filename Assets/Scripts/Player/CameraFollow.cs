// Used to make the camera follow the player smoothly with an offset on the Y-axis.

using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float followSpeed = 2f;
    public float offsetY = 1f;
    public Transform target;


    // Constanly updates the camera position to follow the player
    void Update()
    {
        Vector3 newPosition = new Vector3(target.position.x, target.position.y + offsetY, -10f);
        transform.position = Vector3.Slerp(transform.position, newPosition, followSpeed * Time.deltaTime);
    }
}
