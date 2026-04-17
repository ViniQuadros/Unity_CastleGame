using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    public GameObject myCamera;
    public float parallaxSpeed = 0.5f;

    private float startPos, lenght;

    void Start()
    {
        startPos = transform.position.x;
        lenght = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void FixedUpdate()
    {
        float distance = transform.position.x * parallaxSpeed;
        float movement = myCamera.transform.position.x * (1 - parallaxSpeed);

        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);

        if (movement > startPos + lenght) 
            startPos += lenght;
        else if (movement < startPos - lenght) 
            startPos -= lenght;
    }
}
