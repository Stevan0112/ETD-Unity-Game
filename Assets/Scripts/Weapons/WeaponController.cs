using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("References")]
    public WeaponData currentWeapon;
    public Transform weaponPivot;      // child player, titik pusat rotasi senjata
    public Transform muzzle;           // child weaponPivot, titik keluar projectile
    public SpriteRenderer weaponSprite;
    public LayerMask hitLayers;

    private float nextFireTime = 0f;
    private Camera cam;
    private SpriteRenderer playerSprite;
    private Vector3 weaponPivotLocalPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        playerSprite = GetComponent<SpriteRenderer>();
        if (weaponPivot != null)
            weaponPivotLocalPosition = weaponPivot.localPosition;
        ApplyWeaponVisual();
    }

    void ApplyWeaponVisual()
    {
        if (currentWeapon != null && weaponSprite != null)
            weaponSprite.sprite = currentWeapon.weaponSprite;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentWeapon == null) return;

        AimAtCursor();

        // Klik kiri untuk tembak (Input Manager lama)
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + currentWeapon.fireRate;
        }
    }

    void AimAtCursor()
    {
        if (cam == null || weaponPivot == null) return;

        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        bool facingLeft = mouseWorld.x < transform.position.x;

        if (playerSprite != null)
            playerSprite.flipX = facingLeft;

        weaponPivot.localPosition = new Vector3(
            Mathf.Abs(weaponPivotLocalPosition.x) * (facingLeft ? -1f : 1f),
            weaponPivotLocalPosition.y,
            weaponPivotLocalPosition.z);

        Vector2 dir = mouseWorld - weaponPivot.position;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        weaponPivot.rotation = Quaternion.Euler(0, 0, angle);

        // Flip sprite senjata kalau menghadap kiri (biar nggak terbalik)
        if (weaponSprite != null)
            weaponSprite.flipY = facingLeft;
    }

    void Fire()
    {
        if (currentWeapon.projectilePrefab == null || muzzle == null) return;

        Vector2 dir = muzzle.right; // muzzle.right = arah hadap muzzle

        // Spread
        if (currentWeapon.spreadAngle > 0f)
        {
            float spread = Random.Range(-currentWeapon.spreadAngle, currentWeapon.spreadAngle);
            dir = Quaternion.Euler(0, 0, spread) * dir;
        }

        GameObject proj = Instantiate(
            currentWeapon.projectilePrefab, muzzle.position, Quaternion.identity);

        Projectile p = proj.GetComponent<Projectile>();
        if (p != null)
        {
            p.Initialize(
                dir,
                currentWeapon.damage,
                currentWeapon.projectileSpeed,
                currentWeapon.projectileLifetime,
                hitLayers);
        }
    }
}
