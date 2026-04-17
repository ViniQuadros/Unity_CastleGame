using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    private ShopManager shopManager;
    private PlayerItems playerItems;
    private ResizeCoin resizeCoin;

    public Image icon;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI itemPrice;
    public TextMeshProUGUI itemDamage;
    public TextMeshProUGUI itemCooldown;
    public TextMeshProUGUI itemSpeed;
    private UpdateStatsDescription updateStatsDescription;

    private SwordsStats swordsStats;
    private BootsStats bootsStats;

    private GameObject sellingSword;
    private GameObject sellingBoot;

    private bool isBoots, isSword;

    void Start()
    {
        playerItems = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerItems>();
        shopManager = GameObject.FindGameObjectWithTag("ShopManager").GetComponent<ShopManager>();
    }

    public void SetupSword(GameObject swordObject)
    {
        isSword = true;
        isBoots = false;

        ThrowSword swordScript = swordObject.GetComponent<ThrowSword>();
        SwordsStats sword = swordScript.swordStats;
        swordsStats = sword;
        GetUpdateStats();
        icon.sprite = sword.swordIcon;
        itemName.text = sword.swordName;
        itemPrice.text = sword.price.ToString();
        itemDamage.text = "Damage: " + sword.damage.ToString();
        itemCooldown.text = "Cooldown: " + sword.cooldown.ToString();
        itemSpeed.text = "Speed: " + sword.forceSpeed.ToString();
        sellingSword = swordObject;
    }

    public void SetupBoot(GameObject bootObject)
    {
        isBoots = true;
        isSword = false;
        
        BootsStats boot = bootObject.GetComponent<GetBootsStatus>().GetBootsStats();
        bootsStats = boot;
        GetUpdateStats();
        icon.sprite = boot.bootIcon;
        itemName.text = boot.bootName;
        itemPrice.text = boot.price.ToString();
        itemSpeed.text = "Speed: " + boot.speed.ToString();
        sellingBoot = bootObject;
    }

    private void GetUpdateStats()
    {
        GameObject updateStatsObj = GameObject.FindGameObjectWithTag("UpdateStats");
        if (updateStatsObj != null)
        {
            updateStatsDescription = updateStatsObj.GetComponent<UpdateStatsDescription>();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isSword)
        {
            updateStatsDescription.UpdateDescription(swordsStats.swordName, swordsStats.description);
        }

        if (isBoots)
        {
            updateStatsDescription.UpdateDescription(bootsStats.bootName, bootsStats.description);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isSword)
        {
            if (playerItems.GetTotalMoney() >= swordsStats.price)
            {
                BuyNewSword();
                shopManager.PlayPurchaseSound();
                resizeCoin = GameObject.FindGameObjectWithTag("CoinHolder").GetComponent<ResizeCoin>();
                shopManager.UpdateCoinUI();
                if (resizeCoin != null)
                {
                    resizeCoin.DestroyCoins(swordsStats.price);
                }
            }
            else
            {
                PurchaseError();
            }
        }
        else if (isBoots)
        {
            if (playerItems.GetTotalMoney() >= bootsStats.price)
            {
                BuyNewBoots();
                resizeCoin = GameObject.FindGameObjectWithTag("CoinHolder").GetComponent<ResizeCoin>();
                shopManager.PlayPurchaseSound();
                shopManager.UpdateCoinUI();
                if (resizeCoin != null)
                {
                    resizeCoin.DestroyCoins(bootsStats.price);
                }
            }
            else
            {
                PurchaseError();
            }
        }
    }

    private void PurchaseError()
    {
        shopManager.ShowWarningMessage();
        shopManager.PlayErrorSound();
    }

    private void BuyNewSword()
    {
        playerItems.SetNewSword(sellingSword);
        shopManager.RemoveSword(sellingSword);
        Destroy(gameObject);
    }

    private void BuyNewBoots()
    {
        playerItems.SetNewBoot(sellingBoot);
        shopManager.RemoveBoots(sellingBoot);
        Destroy(gameObject);
    }
}
