using UnityEngine;
using UnityEngine.InputSystem;

public class AutoWeapon : MonoBehaviour
{
    [Header("Weapon Mode")]
    public bool useBulletMode = false;

    [Header("Water Hose Particle Settings")]
    public ParticleSystem waterSprayParticle;
    public float nozzleOffsetX = 0.1f;
    public float nozzleOffsetY = -0.064f;
    public float flipDeadzone = 0.15f;      // Mencegah flip bolak-balik saat membidik lurus atas/bawah

    [Header("Bullet Settings (Disimpan untuk Nanti)")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireInterval = 0.5f;

    private Camera mainCam;
    private SpriteRenderer playerSprite;
    private ParticleSystemRenderer waterRenderer;
    private float fireTimer;
    private bool isFacingLeft = false;

    void Start()
    {
        mainCam = Camera.main;
        playerSprite = GetComponentInParent<SpriteRenderer>();

        if (waterSprayParticle != null)
            waterRenderer = waterSprayParticle.GetComponent<ParticleSystemRenderer>();

        UpdateWeaponMode();
    }

    void Update()
    {
        AimAtMouse();

        if (useBulletMode)
        {
            if (waterSprayParticle != null && waterSprayParticle.isPlaying)
                waterSprayParticle.Stop();

            HandleAutoFire();
        }
        else
        {
            if (waterSprayParticle != null && !waterSprayParticle.isPlaying)
                waterSprayParticle.Play();
        }
    }

    public void UpdateWeaponMode()
    {
        if (waterSprayParticle == null) return;

        if (useBulletMode)
            waterSprayParticle.Stop();
        else
            waterSprayParticle.Play();
    }

    private void AimAtMouse()
    {
        if (Mouse.current == null || mainCam == null) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, 0f));
        mouseWorldPos.z = 0f;

        // Hitung arah dari tengah badan Player (parent) agar sudut putaran stabil dan tidak melompat
        Vector3 originPos = transform.parent != null ? transform.parent.position : transform.position;
        Vector2 aimDirection = (mouseWorldPos - originPos).normalized;

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Hanya balik arah hadap jika mouse benar-benar melewati batas tengah (deadzone)
        if (aimDirection.x < -flipDeadzone)
            isFacingLeft = true;
        else if (aimDirection.x > flipDeadzone)
            isFacingLeft = false;

        if (playerSprite != null)
            playerSprite.flipX = isFacingLeft;

        // Pindahkan titik pangkal selang dengan mulus
        float targetX = isFacingLeft ? -Mathf.Abs(nozzleOffsetX) : Mathf.Abs(nozzleOffsetX);
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            new Vector3(targetX, nozzleOffsetY, 0f),
            Time.deltaTime * 25f
        );

        // Atur layer air: di belakang karakter saat menembak ke atas, di depan saat ke bawah/samping
        if (waterRenderer != null && playerSprite != null)
        {
            waterRenderer.sortingOrder = (aimDirection.y > 0.35f)
                ? playerSprite.sortingOrder - 1
                : playerSprite.sortingOrder + 1;
        }
    }

    private void HandleAutoFire()
    {
        if (bulletPrefab == null || firePoint == null) return;

        fireTimer += Time.deltaTime;
        if (fireTimer >= fireInterval)
        {
            Shoot();
            fireTimer = 0f;
        }
    }

    private void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}