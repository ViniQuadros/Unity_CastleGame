// Manages everything related to the player health

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private Image[] hearts;
    private int maxHealth = 3;
    private int currentHealth = 3;
    private bool isDead = false;
    public float knockbackForceX = 10f;
    public float knockbackForceY = 2f;
    private Vector3 initialPosition;
    public Rigidbody2D rb;
    private bool isKnockbacked = false;

    private AudioSource audioSource;
    public AudioClip hitSound;

    private void Start()
    {
        initialPosition = transform.position;
        audioSource = GetComponent<AudioSource>();
    }

    public void TakeDamage(float direction)
    {
        if (isDead)
            return;

        audioSource.PlayOneShot(hitSound, 0.7f);
        currentHealth--;
        if (currentHealth >= 0 && currentHealth < hearts.Length)
        {
            hearts[currentHealth].gameObject.SetActive(false);
        }

        if (currentHealth <= 0)
        {
            isDead = true;
            StartCoroutine(Die());
            return;
        }
    }

    public void TakeKnockback(float direction, float knockbackForceX1, float knockbackForceY2)
    {
        isKnockbacked = true;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(knockbackForceX1 * direction, knockbackForceY2), ForceMode2D.Impulse);

        Invoke(nameof(EndKnockBack), 0.3f);
    }

    void EndKnockBack()
    {
        isKnockbacked = false;
    }

    public bool IsKnockbacked()
    {
        return isKnockbacked;
    }

    public void Heal() {
        if (currentHealth < maxHealth - 1) {
            currentHealth++;
            hearts[currentHealth].gameObject.SetActive(true);
        }
    }

    private IEnumerator Die()
    {
        isDead = true;
        yield return new WaitForSeconds(1f);
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].gameObject.SetActive(true);
        }
        transform.position = initialPosition;
        currentHealth = maxHealth;
        isDead = false;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
