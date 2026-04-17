using TMPro;
using UnityEngine;

public class CoinCounterUI : MonoBehaviour
{
    public PlayerItems playerItems;
    public TextMeshProUGUI coinText;

    public void SetCoinCounter()
    {
        coinText.text = "You have " + playerItems.GetTotalMoney().ToString() + " coins";
    }
}
