using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 1f;
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;
    public float attackDuration = 0.6f; // Lama musuh terkunci saat menyerang, biar nggak bisa jalan duluan
    public LayerMask playerLayers;
    public Transform attackPoint;

    [Header("Animation")]
    public string attackTriggerName = "Attack";
    public bool IsAttacking { get; private set; } = false;

    private float nextAttackTime = 0f;
    private float attackEndTime = 0f;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // Lepas status attack kalau durasinya sudah lewat
        if (IsAttacking && Time.time >= attackEndTime)
            IsAttacking = false;

        if (Time.time < nextAttackTime) return;
        if (IsAttacking) return; // jangan mulai attack baru saat masih attack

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
        IsAttacking = true;
        attackEndTime = Time.time + attackDuration;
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