using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Target")]
    public LayerMask hitLayers;

    private float damage;
    private float speed;
    private float lifetime;
    private Vector2 direction;

    public void Initialize(Vector2 dir, float dmg, float spd, float life, LayerMask layers)
    {
        direction = dir.normalized;
        damage = dmg;
        speed = spd;
        lifetime = life;
        hitLayers = layers;

        // Rotasi sprite mengikuti arah
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & hitLayers) == 0) return;

        Health health = other.GetComponent<Health>();
        if (health != null)
            health.TakeDamage(damage);

        Destroy(gameObject);
    }
}
