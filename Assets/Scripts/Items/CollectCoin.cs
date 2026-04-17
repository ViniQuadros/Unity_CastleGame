// Handles the interactions with the collectable coins in the game.

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CollectCoin : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    private CursorManager cursorManager;
    private GameObject coinBag;
    private Camera mainCamera;
    private bool dragging = false;
    private Rigidbody2D rb;

    public bool canDrag = true;

    private void Start()
    {
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        cursorManager = GameObject.FindGameObjectWithTag("CursorManager").GetComponent<CursorManager>();
        coinBag = GameObject.FindGameObjectWithTag("CoinBag");
    }

    void Update()
    {
        if (!dragging)
            return;

        if (canDrag)
        {
            Vector3 mousePos = Mouse.current.position.ReadValue();
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);
            worldPos.z = 0f;

            transform.position = worldPos;
            cursorManager.SetClickCursor();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        dragging = true;
        coinBag.transform.localScale = coinBag.transform.localScale * 1.5f;
        rb.excludeLayers = LayerMask.GetMask("Player");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        dragging = false;
        coinBag.transform.localScale = coinBag.transform.localScale / 1.5f;
        rb.includeLayers = LayerMask.GetMask("Player");
        rb.gameObject.SetActive(true);
        cursorManager.SetDefaultCursor();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        cursorManager.SetClickCursor();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        cursorManager.SetDefaultCursor();
    }

    public void DisableLayerCollision()
    {
        rb.excludeLayers |= LayerMask.GetMask("Floor");
    }

    public void EnableLayerCollision()
    {
        rb.excludeLayers &= ~LayerMask.GetMask("Floor");
    }
}
