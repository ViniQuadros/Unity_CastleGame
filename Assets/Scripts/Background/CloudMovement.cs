//Move the clouds from right to left and reset their position and scale when they go off-screen.

using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    public float speed = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.localScale = Vector3.one * Random.Range(3f, 5f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        if (transform.position.x < -70f) //Temporary off-screen reset hard coded value
        {
            float randomY = Random.Range(-1f, -3f);
            transform.position = new Vector3(70f, randomY, transform.position.z);
            transform.localScale = Vector3.one * Random.Range(3f, 5f);
        }
    }
}
