using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Health))]
public class PlayerRespawn : MonoBehaviour
{
    [Header("Respawn")]
    public Transform respawnPoint; // titik respawn (bisa checkpoint)
    public float respawnDelay = 1.5f; // jeda sebelum respawn

    [Header("Visual")]
    public SpriteRenderer playerSprite;
    public SpriteRenderer weaponSprite;

    private Health health;
    private Rigidbody2D rb;
    private bool isRespawning = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody2D>();

        health.OnDeathEvent += HandleDeath;

        if (respawnPoint == null)
            respawnPoint = transform; // fallback: posisi awal player
    }

    void HandleDeath()
    {
        if (isRespawning) return;
        isRespawning = true;

        // Matikan kontrol & combat
        var movement = GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;

        var weapon = GetComponent<WeaponController>();
        if (weapon != null) weapon.enabled = false;

        // Stop velocity
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // Sembunyikan sprite (karena nggak ada animasi mati)
        SetSpriteVisible(false);

        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        // Pindah ke respawn point
        transform.position = respawnPoint.position;

        // Reset health
        health.ResetHealth();

        // Tampilkan lagi
        SetSpriteVisible(true);

        // Aktifkan lagi kontrol & combat
        var movement = GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = true;

        var weapon = GetComponent<WeaponController>();
        if (weapon != null) weapon.enabled = true;

        isRespawning = false;
    }

    void SetSpriteVisible(bool visible)
    {
        if (playerSprite != null) playerSprite.enabled = visible;
        if (weaponSprite != null) weaponSprite.enabled = visible;
    }
}
