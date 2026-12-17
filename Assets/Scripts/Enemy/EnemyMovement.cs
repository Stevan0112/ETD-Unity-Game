using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float detectionRange = 5f;
    public float stopDistance = 0.9f; // jarak berhenti biar nggak nabrak player

    [Header("Target")]
    public Transform player;

    private Rigidbody2D rb;
    private Animator animator;
    private EnemyCombat combat;
    private Vector2 movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        combat = GetComponent<EnemyCombat>();

        // Kalau player belum di-assign, cari otomatis berdasarkan tag
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        // Kalau sedang attack, jangan bergerak
        if (combat != null && combat.IsAttacking)
        {
            movement = Vector2.zero;
            if (animator != null)
                animator.SetBool("IsMoving", false);
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRange && distance > stopDistance)
        {
            // Arah menuju player
            Vector2 direction = (player.position - transform.position).normalized;
            movement = direction;

            // Flip sprite sesuai arah horizontal
            if (direction.x > 0.01f)
                transform.localScale = new Vector3(1, 1, 1);
            else if (direction.x < -0.01f)
                transform.localScale = new Vector3(-1, 1, 1);

            if (animator != null)
                animator.SetBool("IsMoving", true);
        }
        else
        {
            movement = Vector2.zero;
            if (animator != null)
                animator.SetBool("IsMoving", false);
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}