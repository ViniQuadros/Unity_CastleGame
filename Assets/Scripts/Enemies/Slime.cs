using System.Collections;
using UnityEngine;

public class Slime : EnemyClass
{
    private Rigidbody2D rb;
    private float direction;
    private bool hasChangedDirection = false;
    private float lostSightTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        direction = Mathf.Sign(transform.localScale.x);
        stats.canAttack = true;
        stats.isChasing = false;
        stats.maxHealth = Random.Range(stats.minHealth, stats.maxHealth + 1);
        stats.health = stats.maxHealth;
        healthBarBehavior.SetHealth(stats.health, stats.maxHealth);
    }

    void Update()
    {
        Detect();

        if (stats.isChasing)
        {
            if (PlayerInAttackRange() && stats.canAttack)
                StartCoroutine(Attack());
            else
                Chase();
        }
        else
        {
            Patrol();
        }
    }

    private void Patrol()
    {
        if (!stats.canAttack)
            return;

        rb.linearVelocity = new Vector2(direction * stats.speed, rb.linearVelocity.y);

        if (!hasChangedDirection)
        {
            hasChangedDirection = true;
            StartCoroutine(ChangeDirection());
        }
    }

    private void Detect()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, stats.detectionRadius, LayerMask.GetMask("Player"));

        if (hit != null)
        {
            stats.isChasing = true;
            lostSightTimer = 0f;
        }
        else if (stats.isChasing)
        {
            lostSightTimer += Time.deltaTime;
            if (lostSightTimer >= 3f)
                stats.isChasing = false;
        }
    }

    private void Chase()
    {
        if (!stats.canAttack)
            return;

        float dir = Mathf.Sign(player.position.x - transform.position.x);
        rb.linearVelocity = new Vector2(dir * stats.chaseSpeed, rb.linearVelocity.y);

        if (dir > 0 && direction < 0 || dir < 0 && direction > 0)
            Flip();
    }

    private void Flip()
    {
        direction *= -1;
        transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
    }

    private bool PlayerInAttackRange()
    {
        return Vector2.Distance(transform.position, player.position) <= stats.attackRange;
    }

    private IEnumerator ChangeDirection()
    {
        yield return new WaitForSeconds(Random.Range(stats.minPatrolTime, stats.maxPatrolTime + 1));
        Flip();
        hasChangedDirection = false;
    }

    private IEnumerator Attack()
    {
        stats.canAttack = false;
        float dir = Mathf.Sign(player.position.x - transform.position.x);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(dir * stats.attackForceX, stats.attackForceY), ForceMode2D.Impulse);
        yield return new WaitForSeconds(stats.attackCooldown);
        stats.canAttack = true;
    }
}
