using UnityEngine;

public class CastleManager : MonoBehaviour
{
    public int currentCastleLevel = 0;
    public int upgradePrice = 3;
    public int currentCoinAmount = 0;
    public Sprite[] castleLevels;
    private SpriteRenderer spriteRenderer;
    private HorizontalPriceSpacing priceSpacing;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        priceSpacing = GetComponent<HorizontalPriceSpacing>();
    }

    private void Start()
    {
        priceSpacing.ResetPricePosition(upgradePrice);
    }

    public void CheckForUpgrade()
    {
        currentCoinAmount++;
        if (currentCoinAmount == upgradePrice)
        {
            UpgradeCastle();
            Debug.Log("Upgrading");
        }
    }

    public void UpgradeCastle()
    {
        currentCastleLevel++;
        spriteRenderer.sprite = castleLevels[currentCastleLevel];

        switch (currentCastleLevel)
        {
            case 1:
                upgradePrice = 5;
                break;
            case 2:
                upgradePrice = 10;
                break;
            case 3:
                upgradePrice = 20;
                break;
        }

        currentCoinAmount = 0;
        priceSpacing.ClearPrices();
        priceSpacing.ResetPricePosition(upgradePrice);
    }
}
