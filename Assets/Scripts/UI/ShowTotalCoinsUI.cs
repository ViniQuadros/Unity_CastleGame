using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ShowTotalCoinsUI : MonoBehaviour
{
    public PlayerItems playerItems;

    public RectTransform areaTransform;
    public GameObject coinImagePrefab;
    public float spawnRadius = 50f;

    public void SpawnCoinsSprites()
    {
        int totalCoins = playerItems.GetTotalMoney();

        foreach (Transform child in areaTransform)
            Destroy(child.gameObject);

        for (int i = 0; i < totalCoins; i++)
        {
            GameObject coin = Instantiate(coinImagePrefab, areaTransform);

            Vector2 randomPoint = Random.insideUnitCircle * spawnRadius;
            coin.GetComponent<RectTransform>().anchoredPosition = randomPoint;
        }
    }
}