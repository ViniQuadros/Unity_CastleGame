using System.Collections;
using UnityEngine;

public class Bat : EnemyClass
{
    [Header("Attack Settings")]
    public float riseHeight = 3f;
    public float diveDuration = 0.5f;
    public float riseSpeedMultiplier = 1.2f;

    private Vector2 startPosition;
    private bool isAttacking;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        stats.health = Random.Range(stats.minHealth, stats.maxHealth + 1);
    }

    private void Start()
    {
        healthBarBehavior.SetHealth(stats.health, stats.maxHealth);
    }

    void Update()
    {
        if (player == null || isAttacking)
            return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= stats.detectionRadius && stats.canAttack)
        {
            StartCoroutine(AttackRoutine());
        }
        else
        {
            Hover();
        }
    }

    // -----------------------------
    // Idle hovering movement
    // -----------------------------
    void Hover()
    {
        transform.position += Vector3.up * Mathf.Sin(Time.time * stats.speed) * Time.deltaTime;
    }

    // -----------------------------
    // Attack logic
    // -----------------------------
    private IEnumerator AttackRoutine()
    {
        stats.canAttack = false;
        isAttacking = true;

        startPosition = transform.position;

        //Rise
        Vector2 riseTarget = startPosition + Vector2.up * riseHeight;
        while (Vector2.Distance(transform.position, riseTarget) > 0.05f)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                riseTarget,
                stats.chaseSpeed * riseSpeedMultiplier * Time.deltaTime
            );
            yield return null;
        }

        // Dive toward player (arc-like)
        Vector2 diveStart = transform.position;
        Vector2 diveEnd = player.position;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / diveDuration;

            Vector2 pos = Vector2.Lerp(diveStart, diveEnd, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * stats.attackForceY;

            transform.position = pos;
            yield return null;
        }

        // PHASE 3: Return to air
        while (Vector2.Distance(transform.position, startPosition) > 0.05f)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                startPosition,
                stats.chaseSpeed * Time.deltaTime
            );
            yield return null;
        }

        isAttacking = false;
        yield return new WaitForSeconds(stats.attackCooldown);
        stats.canAttack = true;
    }
}
