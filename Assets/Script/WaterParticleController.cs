using System.Collections.Generic;
using UnityEngine;

public class WaterParticleController : MonoBehaviour
{
    [Header("Water Base Stats")]
    public float damagePerHit = 5f;
    public float waterGrowAmount = 8f;
    public int extinguishRadius = 2;

    [Header("Area Spray Detection")]
    public float sprayRange = 2.5f;
    public float sprayRadius = 1.2f;
    public float sprayTickInterval = 0.15f;

    private float baseDamage;
    private float baseRange;
    private float baseRadius;
    private float baseTickInterval;
    private float baseStartSpeed;
    private float baseShapeAngle;

    private ParticleSystem partSystem;
    private List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();
    private float sprayTimer;

    void Awake()
    {
        partSystem = GetComponent<ParticleSystem>();

        baseDamage = damagePerHit;
        baseRange = sprayRange;
        baseRadius = sprayRadius;
        baseTickInterval = sprayTickInterval;

        if (partSystem != null)
        {
            baseStartSpeed = partSystem.main.startSpeed.constant;
            baseShapeAngle = partSystem.shape.angle;
        }
    }

    public void SetUpgradeLevel(int lv)
    {
        int clampedLv = Mathf.Clamp(lv, 0, 5);
        float dmgMultiplier = 1f + (0.10f * clampedLv);
        float statMultiplier = 1f + (0.08f * clampedLv);

        damagePerHit = baseDamage * dmgMultiplier;
        sprayRange = baseRange * statMultiplier;
        sprayRadius = baseRadius * statMultiplier;
        sprayTickInterval = baseTickInterval / statMultiplier;

        if (partSystem != null)
        {
            var main = partSystem.main;
            main.startSpeed = baseStartSpeed * statMultiplier;

            var shape = partSystem.shape;
            shape.angle = baseShapeAngle * statMultiplier;
        }
    }

    void Update()
    {
        if (partSystem == null || !partSystem.isPlaying) return;

        sprayTimer += Time.deltaTime;
        if (sprayTimer >= sprayTickInterval)
        {
            sprayTimer = 0f;
            ApplyWaterArea();
        }
    }

    private Vector2 GetSprayCenter()
    {
        Vector2 forwardDir = ((Vector2)transform.right).normalized;
        return (Vector2)transform.position + forwardDir * (sprayRange * 0.5f);
    }

    private void ApplyWaterArea()
    {
        Vector2 sprayCenter = GetSprayCenter();

        if (GroundBurnManager.Instance != null)
        {
            GroundBurnManager.Instance.ExtinguishAreaAround(sprayCenter, extinguishRadius);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(sprayCenter, sprayRadius);
        HashSet<TreeGrowth> wateredTrees = new HashSet<TreeGrowth>();

        foreach (Collider2D hit in hits)
        {
            TreeGrowth tree = hit.GetComponentInParent<TreeGrowth>();
            if (tree != null && !wateredTrees.Contains(tree))
            {
                wateredTrees.Add(tree);
                tree.WaterTree(waterGrowAmount);
            }

            if (hit.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = hit.GetComponentInParent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(damagePerHit);
                }
            }
        }
    }

    void OnParticleCollision(GameObject other)
    {
        if (partSystem == null) return;

        int numEvents = partSystem.GetCollisionEvents(other, collisionEvents);
        for (int i = 0; i < numEvents; i++)
        {
            if (GroundBurnManager.Instance != null)
            {
                GroundBurnManager.Instance.ExtinguishAreaAround(collisionEvents[i].intersection, extinguishRadius);
            }
        }

        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(damagePerHit);
        }

        TreeGrowth tree = other.GetComponentInParent<TreeGrowth>();
        if (tree != null)
            tree.WaterTree(waterGrowAmount);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(GetSprayCenter(), sprayRadius);
    }
}