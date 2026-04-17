using System.Collections;
using UnityEngine;

public class CoinMovement : MonoBehaviour
{
    private float distance = 25f;
    private float speed = 2f;
    private float duration = 1.5f;

    private void Start()
    {
        StartCoroutine(ConstantMovement());
    }

    private IEnumerator ConstantMovement()
    {
        float elapsedTime = 0f;
        
        Vector3 startingPosition = transform.position;
        Vector3 targetPosition = startingPosition + new Vector3(0, distance, 0);

        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startingPosition, targetPosition, (elapsedTime / duration));
            elapsedTime += Time.deltaTime * speed;
            yield return null;
        }

        distance *= -1;
        StartCoroutine(ConstantMovement());
    }
}
