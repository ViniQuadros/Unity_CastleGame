// Spawn a random item from a predefined list in the dirt pile

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpawnRandomItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,IPointerClickHandler
{
    public CursorManager cursorManager;
    protected bool canSpawn = false;
    [SerializeField] private GameObject[] itemsToSpawn;

    protected AudioSource audioSource;
    public AudioClip spawnSound;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        canSpawn = true;
        cursorManager.SetClickCursor();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (canSpawn)
        {
            ClickInteraction();
        }
    }

    public virtual void ClickInteraction()
    {
        GameObject item = Instantiate(itemsToSpawn[Random.Range(0, itemsToSpawn.Length)], transform.position, Quaternion.identity);
        item.GetComponent<Rigidbody2D>().AddForce(Vector2.up * Random.Range(2f, 5f), ForceMode2D.Impulse);
        cursorManager.SetDefaultCursor();
        StartCoroutine(DestroySelf());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        cursorManager.SetDefaultCursor();
    }

    private IEnumerator DestroySelf()
    {
        audioSource.PlayOneShot(spawnSound, 0.7f);
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
        gameObject.GetComponent<Collider2D>().enabled = false;
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
