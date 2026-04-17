using UnityEngine;

public class Payment : MonoBehaviour
{
    private CastleManager castleManager;
    private bool hasCoin = false;

    private void Start()
    {
        castleManager = GetComponentInParent<CastleManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin") && !hasCoin)
        {
            collision.transform.SetParent(transform, false);
            collision.transform.localPosition = Vector3.zero;
            collision.transform.localScale = Vector3.one;

            Rigidbody2D coinRb = collision.gameObject.GetComponent<Rigidbody2D>();
            coinRb.simulated = false;
            CollectCoin thisCoin = collision.GetComponent<CollectCoin>();
            thisCoin.canDrag = false;

            hasCoin = true;
            castleManager.CheckForUpgrade();
        }
    }
}
