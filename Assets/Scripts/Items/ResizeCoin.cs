using System.Collections.Generic;
using UnityEngine;

public class ResizeCoin : MonoBehaviour
{
    [SerializeField] private PlayerItems playerItems;
    private HashSet<GameObject> coinsInside = new HashSet<GameObject>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Coin")) return;

        if (coinsInside.Add(collision.gameObject))
        {
            collision.transform.SetParent(transform, true);
            collision.transform.localScale *= 0.5f;

            if (collision.TryGetComponent(out CollectCoin collectCoin))
                collectCoin.DisableLayerCollision();

            playerItems.AddTotalMoney();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Coin")) return;

        if (coinsInside.Remove(collision.gameObject))
        {
            collision.transform.SetParent(null);
            collision.transform.localScale *= 2;

            if (collision.TryGetComponent(out CollectCoin collectCoin))
                collectCoin.EnableLayerCollision();

            playerItems.RemoveTotalMoney(1);
        }
    }

    public void DestroyCoins(int price)
    {
        for (int i = 0; i < price; i++)
        {
            Transform child = transform.GetChild(i);
            if (child != null)
            {
                Destroy(child.gameObject);
            }
        }
    }
}
