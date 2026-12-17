using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    [Header("Identity")]
    public string weaponName = "Weapon";
    public Sprite weaponSprite;

    [Header("Stats")]
    public float damage = 10f;
    public float fireRate = 0.5f;        // detik antar tembakan
    public float projectileSpeed = 10f;
    public float projectileLifetime = 2f;

    [Header("Projectile")]
    public GameObject projectilePrefab;

    [Header("Spread (opsional)")]
    [Range(0f, 45f)]
    public float spreadAngle = 0f;
}