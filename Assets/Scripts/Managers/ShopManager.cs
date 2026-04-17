using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public Canvas shopCanvas;
    public List<GameObject> allSwordsObjects;
    public List<GameObject> allBootsObjects;

    public GameObject buttonSwordPrefab;
    public GameObject buttonBootsPrefab;
    public VerticalLayoutGroup buttonParent;

    public GameObject warningMessagePanel;
    public Transform warningMessageSpawnPoint;

    [SerializeField] private ShowTotalCoinsUI showTotalCoinsUI;
    [SerializeField] private CoinCounterUI coinCounterUI;

    private AudioSource audioSource;
    public AudioClip purchaseSound;
    public AudioClip errorSound;

    private void Start()
    {
        shopCanvas.gameObject.SetActive(false);
        audioSource = GetComponent<AudioSource>();
    }

    public void OpenShop(string shopName)
    {
        shopCanvas.gameObject.SetActive(true);
        Time.timeScale = 0f;

        UpdateCoinUI();

        if (shopName == "Sword")
        {
            foreach (GameObject sword in allSwordsObjects)
            {
                GameObject buttonObj = Instantiate(buttonSwordPrefab, buttonParent.transform);
                ShopItemUI shopItemUI = buttonObj.GetComponent<ShopItemUI>();
                shopItemUI.SetupSword(sword);
            }
        }

        if (shopName == "Boot")
        {
            foreach (GameObject boot in allBootsObjects)
            {
                GameObject buttonObj = Instantiate(buttonBootsPrefab, buttonParent.transform);
                ShopItemUI shopItemUI = buttonObj.GetComponent<ShopItemUI>();
                shopItemUI.SetupBoot(boot);
            }
        }
    }

    public void RemoveSword(GameObject sword)
    {
        allSwordsObjects.Remove(sword);
    }

    public void RemoveBoots(GameObject boots)
    {
        allBootsObjects.Remove(boots);
    }

    public void QuitShop()
    {
        shopCanvas.gameObject.SetActive(false);
        Time.timeScale = 1f;
        foreach (Transform child in buttonParent.transform)
        {
            Destroy(child.gameObject);
        }
    }

    public void UpdateCoinUI()
    {
        coinCounterUI.SetCoinCounter();
        showTotalCoinsUI.SpawnCoinsSprites();
    }

    public void ShowWarningMessage()
    {
        StartCoroutine(UpdateMessage());
    }

    private IEnumerator UpdateMessage()
    {
        GameObject message = Instantiate(warningMessagePanel, shopCanvas.transform);

        float elapsedTime = 0f;

        while (elapsedTime < 2f)
        {
            elapsedTime += Time.unscaledDeltaTime;
            message.transform.localPosition = new Vector3(
                message.transform.localPosition.x,
                Mathf.Lerp(0f, 100f, elapsedTime / 2f),
                message.transform.localPosition.z
            );
            yield return null;
        }

        Destroy(message);
    }

    public void PlayPurchaseSound()
    {
        audioSource.PlayOneShot(purchaseSound);
    }

    public void PlayErrorSound()
    {
        audioSource.PlayOneShot(errorSound, 0.7f);
    }
}
