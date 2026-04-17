using UnityEngine;

public class ThrowSword : MonoBehaviour
{
    public SwordsStats swordStats;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Invoke("DestroyAfterTime", 3f);
    }

    public void Throw()
    {
        rb.AddForce(transform.up * swordStats.forceSpeed, ForceMode2D.Impulse);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Slime enemy = collision.GetComponent<Slime>();
            enemy.TakeDamage(swordStats.damage);
            Destroy(gameObject);
        }
    }

    private void DestroyAfterTime()
    {
        Destroy(gameObject);
    }
}
