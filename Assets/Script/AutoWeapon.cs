using UnityEngine;
using UnityEngine.InputSystem;

public class AutoWeapon : MonoBehaviour
{
    [Header("Water Hose Particle Settings (Mengikuti Kursor)")]
    public ParticleSystem waterSprayParticle;
    public float nozzleOffsetX = 0.1f;
    public float nozzleOffsetY = -0.064f;
    public float flipDeadzone = 0.15f;

    [Header("Acorn Bullet Settings (Auto-Aim Musuh Terdekat)")]
    public bool enableAutoBullet = true;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletAttackRange = 7.5f;
    public float fireInterval = 0.8f;
    public float bulletSpeed = 12f;
    public float bulletDamage = 10f;
    public int projectileCount = 1;
    public float multiShotSpreadAngle = 14f;
    [Range(0f, 1f)] public float critChance = 0.05f;
    public float critMultiplier = 1.5f;

    private float baseBulletDamage;
    private float baseFireInterval;
    private float baseCritChance;
    private int baseProjectileCount;

    private Camera mainCam;
    private SpriteRenderer playerSprite;
    private ParticleSystemRenderer waterRenderer;
    private float fireTimer;
    private bool isFacingLeft = false;

    void Awake()
    {
        baseBulletDamage = bulletDamage;
        baseFireInterval = fireInterval;
        baseCritChance = critChance;
        baseProjectileCount = projectileCount;
    }

    void Start()
    {
        mainCam = Camera.main;
        playerSprite = GetComponentInParent<SpriteRenderer>();

        if (waterSprayParticle != null)
        {
            waterRenderer = waterSprayParticle.GetComponent<ParticleSystemRenderer>();
            if (!waterSprayParticle.isPlaying)
                waterSprayParticle.Play();
        }
    }

    public void SetAcornLevel(int lv)
    {
        int clampedLv = Mathf.Clamp(lv, 0, 5);

        bulletDamage = baseBulletDamage * (1f + 0.10f * clampedLv);
        fireInterval = baseFireInterval / (1f + 0.08f * clampedLv);
        critChance = Mathf.Min(1f, baseCritChance + (0.03f * clampedLv));

        // Extra Acorn +1 pada Lv 1, Lv 3, dan Lv 5
        int extraAcorns = (clampedLv + 1) / 2;
        projectileCount = baseProjectileCount + extraAcorns;
    }

    void Update()
    {
        AimWaterHoseAtMouse();

        if (waterSprayParticle != null && !waterSprayParticle.isPlaying)
            waterSprayParticle.Play();

        if (enableAutoBullet)
        {
            HandleAutoAimFire();
        }
    }

    private void AimWaterHoseAtMouse()
    {
        if (Mouse.current == null || mainCam == null) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, 0f));
        mouseWorldPos.z = 0f;

        Vector3 originPos = transform.parent != null ? transform.parent.position : transform.position;
        Vector2 aimDirection = (mouseWorldPos - originPos).normalized;

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (aimDirection.x < -flipDeadzone)
            isFacingLeft = true;
        else if (aimDirection.x > flipDeadzone)
            isFacingLeft = false;

        if (playerSprite != null)
            playerSprite.flipX = isFacingLeft;

        float targetX = isFacingLeft ? -Mathf.Abs(nozzleOffsetX) : Mathf.Abs(nozzleOffsetX);
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            new Vector3(targetX, nozzleOffsetY, 0f),
            Time.deltaTime * 25f
        );

        if (waterRenderer != null && playerSprite != null)
        {
            waterRenderer.sortingOrder = (aimDirection.y > 0.35f)
                ? playerSprite.sortingOrder - 1
                : playerSprite.sortingOrder + 1;
        }
    }

    private void HandleAutoAimFire()
    {
        if (bulletPrefab == null) return;

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            Transform targetEnemy = FindNearestEnemy();
            if (targetEnemy != null)
            {
                ShootAtTarget(targetEnemy.position);
                fireTimer = fireInterval;
            }
        }
    }

    private Transform FindNearestEnemy()
    {
        Vector3 origin = transform.parent != null ? transform.parent.position : transform.position;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        Transform closest = null;
        float shortestDistance = bulletAttackRange;

        foreach (GameObject enemyObj in enemies)
        {
            if (enemyObj == null || !enemyObj.activeInHierarchy) continue;

            float dist = Vector2.Distance(origin, enemyObj.transform.position);
            if (dist <= shortestDistance)
            {
                shortestDistance = dist;
                closest = enemyObj.transform;
            }
        }

        return closest;
    }

    private void ShootAtTarget(Vector3 targetPos)
    {
        Vector3 spawnOrigin = firePoint != null
            ? firePoint.position
            : (transform.parent != null ? transform.parent.position : transform.position);
        spawnOrigin.z = 0f;

        Vector2 baseDir = ((Vector2)targetPos - (Vector2)spawnOrigin).normalized;
        float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;

        float totalSpread = multiShotSpreadAngle * (projectileCount - 1);
        float startAngle = baseAngle - (totalSpread * 0.5f);

        for (int i = 0; i < projectileCount; i++)
        {
            float currentAngle = startAngle + (multiShotSpreadAngle * i);
            float rad = currentAngle * Mathf.Deg2Rad;
            Vector2 shootDir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            GameObject projObj = Instantiate(bulletPrefab, spawnOrigin, Quaternion.Euler(0f, 0f, currentAngle));

            AcornBullet acorn = projObj.GetComponent<AcornBullet>();
            if (acorn != null)
            {
                bool isCrit = Random.value <= critChance;
                float finalDamage = isCrit ? bulletDamage * critMultiplier : bulletDamage;
                acorn.Initialize(shootDir, bulletSpeed, finalDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.85f);
        Vector3 origin = transform.parent != null ? transform.parent.position : transform.position;
        Gizmos.DrawWireSphere(origin, bulletAttackRange);
    }
}