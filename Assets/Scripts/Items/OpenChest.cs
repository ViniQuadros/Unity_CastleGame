using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class OpenChest : SpawnRandomItem
{
    public AudioClip coinsDroppingSound;

    [SerializeField] GameObject coinPrefab;
    private int maxCoins = 5;
    private int minCoins = 2;
    private int coinsToSpawn = 0;
    private bool isOpened = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public override void ClickInteraction()
    {
        if (!isOpened)
        {
            StartCoroutine(SpawnCoins());
        }
    }

    private IEnumerator SpawnCoins()
    {
        isOpened = true;
        coinsToSpawn = Random.Range(minCoins, maxCoins + 1);
        for (int i = 0; i < coinsToSpawn; i++)
        {
            GameObject coin = Instantiate(coinPrefab, transform.position, Quaternion.identity);
            coin.GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-2f, 2f), Random.Range(2f, 5f)), ForceMode2D.Impulse);
            audioSource.PlayOneShot(coinsDroppingSound, 0.8f);
            yield return new WaitForSeconds(0.1f);
        }
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
