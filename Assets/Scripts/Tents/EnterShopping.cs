using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class EnterShopping : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public CursorManager cursorManager;
    public ShopManager shopManager;

    public void OnPointerEnter(PointerEventData eventData)
    {
        cursorManager.SetClickCursor();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        shopManager.OpenShop(gameObject.tag);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        cursorManager.SetDefaultCursor();
    }
}
