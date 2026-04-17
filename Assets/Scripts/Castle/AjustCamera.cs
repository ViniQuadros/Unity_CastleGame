using System.Collections;
using UnityEngine;

public class AjustCamera : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(PushCamera());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(PullCamera());
        }
    }

    private IEnumerator PushCamera()
    {
        float elapsedTime = 0f;

        while (elapsedTime < 1f)
        {
            playerCamera.orthographicSize = Mathf.Lerp(playerCamera.orthographicSize, 12f, (elapsedTime / 1f));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        playerCamera.orthographicSize = 12f;
    }

    private IEnumerator PullCamera()
    {
        float elapsedTime = 0f;

        while (elapsedTime < 1f)
        {
            playerCamera.orthographicSize = Mathf.Lerp(playerCamera.orthographicSize, 8f, (elapsedTime / 1f));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        playerCamera.orthographicSize = 8f;
    }
}
