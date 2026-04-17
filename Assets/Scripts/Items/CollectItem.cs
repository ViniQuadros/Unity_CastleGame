//Script to collect different items

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class CollectItem : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    private CursorManager cursorManager;

    private AudioSource audioSource;
    public AudioClip collectSound;

    private void Start()
    {
        cursorManager = GameObject.FindGameObjectWithTag("CursorManager").GetComponent<CursorManager>();
        audioSource = GetComponent<AudioSource>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        PlayerItems playerItems = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerItems>();

        if (playerItems != null && gameObject.tag == "Feather") 
        {
            playerItems.AddFeather(1);
            cursorManager.SetDefaultCursor();
            StartCoroutine(DestroyItem());
        }

        if (playerItems != null && gameObject.tag == "Healing")
        {
            playerItems.AddHealing(1);
            cursorManager.SetDefaultCursor();
            StartCoroutine(DestroyItem());
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        cursorManager.SetClickCursor();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        cursorManager.SetDefaultCursor();
    }

    private IEnumerator DestroyItem()
    {
        audioSource.PlayOneShot(collectSound, 0.7f);
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
        gameObject.GetComponent<Collider2D>().enabled = false;
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
