using System.Collections.Generic;
using UnityEngine;

public class FireParticleController : MonoBehaviour
{
    [Header("Fire Effect Settings")]
    public float playerDamage = 5f;
    public float treeBurnDamage = 12f;      // Dengan Max HP 50, pohon hancur dalam ~3-4 detik
    public bool burnGroundOnTouch = true;

    [Header("Area Flame Detection")]
    public float flameRange = 2.5f;
    public float flameRadius = 1.1f;
    public float burnTickInterval = 0.25f;

    private ParticleSystem partSystem;
    private List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();
    private float burnTimer;

    void Awake()
    {
        partSystem = GetComponent<ParticleSystem>();
    }

    void Update()
    {
        if (partSystem == null || !partSystem.isPlaying) return;

        burnTimer += Time.deltaTime;
        if (burnTimer >= burnTickInterval)
        {
            burnTimer = 0f;
            ApplyFireArea();
        }
    }

    private Vector2 GetFlameCenter()
    {
        Vector2 forwardDir = ((Vector2)transform.right).normalized;
        return (Vector2)transform.position + forwardDir * (flameRange * 0.5f);
    }

    private void ApplyFireArea()
    {
        Vector2 flameCenter = GetFlameCenter();

        if (burnGroundOnTouch && GroundBurnManager.Instance != null)
        {
            GroundBurnManager.Instance.BurnTileAtWorldPos(flameCenter);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(flameCenter, flameRadius);
        HashSet<TreeGrowth> damagedTrees = new HashSet<TreeGrowth>();

        foreach (Collider2D hit in hits)
        {
            TreeGrowth tree = hit.GetComponentInParent<TreeGrowth>();
            if (tree != null && !damagedTrees.Contains(tree))
            {
                damagedTrees.Add(tree);
                tree.BurnTree(treeBurnDamage);
            }

            if (hit.CompareTag("Player"))
            {
                PlayerHealth playerHealth = hit.GetComponentInParent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(playerDamage);
                }
            }
        }
    }

    void OnParticleCollision(GameObject other)
    {
        if (partSystem == null) return;

        if (burnGroundOnTouch)
        {
            int numEvents = partSystem.GetCollisionEvents(other, collisionEvents);
            for (int i = 0; i < numEvents; i++)
            {
                if (GroundBurnManager.Instance != null)
                {
                    GroundBurnManager.Instance.BurnTileAtWorldPos(collisionEvents[i].intersection);
                }
            }
        }

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(playerDamage);
        }

        TreeGrowth tree = other.GetComponentInParent<TreeGrowth>();
        if (tree != null)
            tree.BurnTree(treeBurnDamage);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetFlameCenter(), flameRadius);
    }
}