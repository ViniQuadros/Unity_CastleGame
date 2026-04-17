using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class EnemyClass : MonoBehaviour
{
    public EnemiesStats stats;
    public HealthBarBehavior healthBarBehavior;
    public GameObject coinPrefab;
    public Transform player;
    public int maxCoins;

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            float dir = Mathf.Sign(collision.transform.position.x - transform.position.x);
            player.GetComponent<PlayerHealth>().TakeDamage(dir);
            player.GetComponent<PlayerHealth>().TakeKnockback(dir, stats.attackForceX, stats.attackForceY);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stats.detectionRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stats.attackRange);
    }

    public void TakeDamage(int damage)
    {
        stats.health -= damage;
        stats.canAttack = true;
        stats.isChasing = true;
        healthBarBehavior.SetHealth(stats.health, stats.maxHealth);
        if (stats.health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void OnDestroy()
    {
        int totalCoins = Random.Range(1, maxCoins + 1);

        for (int i = 0; i < totalCoins; i++)
        {
            GameObject coin = Instantiate(coinPrefab, transform.position, Quaternion.identity);
            coin.GetComponent<Rigidbody2D>().AddForce(Vector2.up * Random.Range(2f, 5f), ForceMode2D.Impulse);
        }
    }
}
