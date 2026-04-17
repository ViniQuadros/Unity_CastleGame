using UnityEngine;

[CreateAssetMenu(menuName = "EnemiesStats")]
public class EnemiesStats : ScriptableObject
{
    [Header("Movement")]
    public float speed;
    public float detectionRadius;
    public float minPatrolTime;
    public float maxPatrolTime;

    [Header("Combat")]
    public int minHealth;
    public int maxHealth;
    public int health;
    public int damage;
    public bool isChasing;
    public float chaseSpeed;

    [Header("Attacking")]
    public float attackRange;
    public float attackCooldown;
    public bool canAttack;
    public float attackForceX;
    public float attackForceY;
}
