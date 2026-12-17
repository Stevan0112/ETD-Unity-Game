using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyDeath : MonoBehaviour
{
    [Header("Death")]
    public string deathTriggerName = "Death";
    public float deathDelay = 1f; // sesuaikan dengan panjang animasi death

    private Animator animator;
    private bool hasDied = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        Health health = GetComponent<Health>();
        health.OnDeathEvent += HandleDeath;
    }

    void HandleDeath()
    {
        if (hasDied) return;
        hasDied = true;

        // Matikan movement & combat biar musuh berhenti bertindak
        var movement = GetComponent<EnemyMovement>();
        if (movement != null) movement.enabled = false;

        var combat = GetComponent<EnemyCombat>();
        if (combat != null) combat.enabled = false;

        // Matikan collider biar nggak menghalangi player / projectile
        var colliders = GetComponentsInChildren<Collider2D>();
        foreach (var c in colliders) c.enabled = false;

        // Mainkan animasi death
        if (animator != null)
            animator.SetTrigger(deathTriggerName);

        // Destroy setelah delay
        Destroy(gameObject, deathDelay);
    }
}
