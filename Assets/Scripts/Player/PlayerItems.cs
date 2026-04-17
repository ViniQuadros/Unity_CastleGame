//Manages the current items with the player

using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerItems : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;

    public Transform castle;

    private int featherAmount;
    private int maxFeatherAmount = 3;
    private bool hasUsedFeather = false;

    private int healingAmount;
    private int maxHealingAmount = 3;
    private bool hasUsedHealing;

    private int totalMoney;

    public GameObject sword;
    public Transform swordAttackTransform;
    private bool canAttack = true;

    public GameObject boots;

    public TextMeshProUGUI featherAmountTxt;
    public TextMeshProUGUI healingAmountTxt;

    public SwordCooldownUI cooldownUI;

    void Start()
    {
        featherAmountTxt.text = featherAmount.ToString();
    }

    public void AddFeather(int amount)
    {
        if (featherAmount < maxFeatherAmount)
        {
            featherAmount += amount;
            featherAmountTxt.text = featherAmount.ToString();
        }
    }

    public void UseFeather(int amount)
    {
        featherAmount -= amount;
        featherAmountTxt.text = featherAmount.ToString();
        transform.position = castle.position;
    }

    public void AddHealing(int amount)
    {
        if (healingAmount < maxHealingAmount)
        {
            healingAmount += amount;
            healingAmountTxt.text = healingAmount.ToString();
        }
    }

    public void UseHealing()
    {
        if (playerHealth.GetCurrentHealth() < 3)
        {
            healingAmount -= 1;
            healingAmountTxt.text = healingAmount.ToString();
            playerHealth.Heal();
        }
    }

    public int GetFeathers()
    {
        return featherAmount;
    }

    public int GetHealing()
    {
        return healingAmount;
    }

    public void SwordAttack()
    {
        if (canAttack && sword != null)
        {
            canAttack = false;
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        GameObject throwable = Instantiate(sword, swordAttackTransform.position, swordAttackTransform.rotation);
        ThrowSword throwSword = throwable.GetComponent<ThrowSword>();
        throwSword.Throw();
        cooldownUI.StartCooldown(throwSword.swordStats.cooldown);
        yield return new WaitForSeconds(throwSword.swordStats.cooldown);
        canAttack = true;
    }

    public void SetNewSword(GameObject newSword)
    {
        sword = newSword;
    }

    public void SetNewBoot(GameObject newBoot)
    {
        boots = newBoot;
        BootsStats bootsStats = newBoot.GetComponent<GetBootsStatus>().GetBootsStats();
        playerMovement.movementSpeed = bootsStats.speed;
    }

    public void AddTotalMoney()
    {
        totalMoney += 1;
    }

    public void RemoveTotalMoney(int amount)
    {
        totalMoney -= amount;
    }

    public int GetTotalMoney()
    {
        return totalMoney;
    }
}
