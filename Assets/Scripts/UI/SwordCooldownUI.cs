using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SwordCooldownUI : MonoBehaviour
{
    public Image swordIcon;
    public TextMeshProUGUI counter;

    private void Start()
    {
        counter.text = "";
    }

    public void StartCooldown(float cooldown)
    {
        StartCoroutine(CooldownRoutine(cooldown));
    }

    public IEnumerator CooldownRoutine(float cooldown)
    {
        float timer = cooldown;
        swordIcon.color = new Color(swordIcon.color.r, swordIcon.color.g, swordIcon.color.b, 0.5f);
        while (timer > 0)
        {
            counter.text = Mathf.Ceil(timer).ToString();
            timer -= Time.deltaTime;
            yield return null;
        }
        counter.text = "";
        swordIcon.color = new Color(swordIcon.color.r, swordIcon.color.g, swordIcon.color.b, 1f);
    }
}
