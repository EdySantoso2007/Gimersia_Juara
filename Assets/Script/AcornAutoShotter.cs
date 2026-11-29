using UnityEngine;

public class AcornAutoShooter : MonoBehaviour
{
    [Header("Referensi Prefab Bullet")]
    public GameObject acornBulletPrefab;    // Tarik Prefab "Bullet" ke sini
    public Transform fireOrigin;            // Opsional (kosongkan jika dari tengah Player)

    [Header("Auto-Aim & Jarak Tembak")]
    public float attackRange = 7.5f;        // Jarak deteksi musuh terdekat
    public float fireInterval = 0.8f;       // Jeda antar tembakan (detik)

    [Header("Statistik Peluru")]
    public float bulletSpeed = 12f;
    public float baseDamage = 10f;
    [Range(0f, 1f)] public float critChance = 0.2f; // 20% peluang critical
    public float critMultiplier = 1.5f;             // Critical Damage 1.5x

    private float fireTimer;

    void Start()
    {
        if (fireOrigin == null) fireOrigin = transform;
    }

    void Update()
    {
        if (acornBulletPrefab == null) return;

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            Transform target = FindNearestEnemy();
            if (target != null)
            {
                ShootAt(target.position);
                fireTimer = fireInterval;
            }
        }
    }

    private Transform FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform closest = null;
        float shortestDist = attackRange;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null || !enemy.activeInHierarchy) continue;

            float dist = Vector2.Distance(fireOrigin.position, enemy.transform.position);
            if (dist <= shortestDist)
            {
                shortestDist = dist;
                closest = enemy.transform;
            }
        }

        return closest;
    }

    private void ShootAt(Vector3 targetPos)
    {
        Vector2 dir = ((Vector2)targetPos - (Vector2)fireOrigin.position).normalized;
        Vector3 spawnPos = new Vector3(fireOrigin.position.x, fireOrigin.position.y, 0f);

        GameObject bulletObj = Instantiate(acornBulletPrefab, spawnPos, Quaternion.identity);
        AcornBullet bullet = bulletObj.GetComponent<AcornBullet>();

        if (bullet != null)
        {
            bool isCrit = Random.value <= critChance;
            float finalDamage = isCrit ? baseDamage * critMultiplier : baseDamage;
            bullet.Initialize(dir, bulletSpeed, finalDamage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.8f);
        Vector3 center = fireOrigin != null ? fireOrigin.position : transform.position;
        Gizmos.DrawWireSphere(center, attackRange);
    }
}