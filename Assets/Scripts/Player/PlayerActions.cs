using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerActions : MonoBehaviour
{
    public PlayerItems playerItems;
    private bool canHeal = true;
    private float healCooldown = 2f;

    public void ReturnHome(InputAction.CallbackContext context)
    {
        if (playerItems.GetFeathers() > 0)
        {
            playerItems.UseFeather(1);
        }
    }

    public void TakeHealing(InputAction.CallbackContext context)
    {
        if (playerItems.GetHealing() > 0)
        {
            StartCoroutine(HealingCooldown());
        }
    }

    public void Attack(InputAction.CallbackContext context)
    {
        playerItems.SwordAttack();
    }

    private IEnumerator HealingCooldown()
    {
        playerItems.UseHealing();
        canHeal = false;
        yield return new WaitForSeconds(healCooldown);
        canHeal = true;
    }
}
