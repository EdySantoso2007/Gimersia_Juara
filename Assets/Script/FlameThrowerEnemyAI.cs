using UnityEngine;

public class FlamethrowerEnemyAI : MonoBehaviour
{
    [Header("Movement & Range Settings")]
    public float moveSpeed = 2f;
    public float attackRange = 3.2f;        // Jarak berhenti lalu menyemburkan api
    public float treeSearchRadius = 10f;    // Jarak mencari pohon untuk dibakar

    [Header("Fire Weapon Reference")]
    public Transform firePivot;             // Pivot yang berputar mengarah ke target
    public ParticleSystem fireSprayParticle;

    private Transform currentTarget;
    private Transform playerTransform;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;

        if (fireSprayParticle != null) fireSprayParticle.Stop();
    }

    void Update()
    {
        FindBestTarget();
        AimFireAtTarget();
    }

    void FixedUpdate()
    {
        if (currentTarget == null)
        {
            rb.linearVelocity = Vector2.zero;
            StopFire();
            return;
        }

        float distance = Vector2.Distance(transform.position, currentTarget.position);
        Vector2 direction = (currentTarget.position - transform.position).normalized;

        if (direction.x > 0) spriteRenderer.flipX = false;
        else if (direction.x < 0) spriteRenderer.flipX = true;

        if (distance > attackRange)
        {
            rb.linearVelocity = direction * moveSpeed;
            StopFire();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            StartFire();
        }
    }

    private void FindBestTarget()
    {
        // Prioritaskan mencari pohon terdekat yang belum terbakar
        TreeGrowth[] trees = FindObjectsByType<TreeGrowth>(FindObjectsSortMode.None);
        Transform nearestUnburnedTree = null;
        float closestDist = treeSearchRadius;

        foreach (TreeGrowth tree in trees)
        {
            if (tree.isBurning) continue;

            float dist = Vector2.Distance(transform.position, tree.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                nearestUnburnedTree = tree.transform;
            }
        }

        if (nearestUnburnedTree != null)
        {
            currentTarget = nearestUnburnedTree;
        }
        else if (playerTransform != null && playerTransform.gameObject.activeInHierarchy)
        {
            currentTarget = playerTransform;
        }
        else
        {
            currentTarget = null;
        }
    }

    private void AimFireAtTarget()
    {
        if (firePivot == null || currentTarget == null) return;

        Vector2 dir = (currentTarget.position - firePivot.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        firePivot.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void StartFire()
    {
        if (fireSprayParticle != null && !fireSprayParticle.isPlaying)
            fireSprayParticle.Play();
    }

    private void StopFire()
    {
        if (fireSprayParticle != null && fireSprayParticle.isPlaying)
            fireSprayParticle.Stop();
    }
}