using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 1f;
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;
    public LayerMask playerLayers;
    public Transform attackPoint;

    [Header("Animation")]
    public string attackTriggerName = "Attack";

    private float nextAttackTime = 0f;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time < nextAttackTime) return;

        bool playerInRange = Physics2D.OverlapCircle(
            attackPoint.position, attackRange, playerLayers);
        // Debug.Log($"[{gameObject.name}] playerInRange={playerInRange}");
        if (playerInRange)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        // Debug.Log($"[{gameObject.name}] Attack() dipanggil, trigger: {attackTriggerName}");
        if (animator != null)
            animator.SetTrigger(attackTriggerName);

        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(
            attackPoint.position, attackRange, playerLayers);

        foreach (Collider2D player in hitPlayers)
        {
            Health health = player.GetComponent<Health>();
            if (health != null)
                health.TakeDamage(attackDamage);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
