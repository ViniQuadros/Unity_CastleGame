//Coin bag collision handle

using UnityEngine;

public class FixBagInScene : MonoBehaviour
{
    public Camera mainCamera;
    public float zOffset = 5f;

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, mainCamera.transform.position.z + zOffset);
    }
}
