using UnityEngine;

public class ThornBushSkill : MonoBehaviour
{
    [Header("Offensive Skill Settings")]
    public float effectRadius = 2.8f;
    public float damagePerTick = 12f;
    public float attackInterval = 1.0f;

    private float timer;
    private TreeGrowth plantBase;

    void Awake()
    {
        plantBase = GetComponent<TreeGrowth>();
    }

    void Update()
    {
        // Skill berhenti sementara jika tanaman sedang terbakar
        if (plantBase != null && plantBase.isBurning) return;

        timer += Time.deltaTime;
        if (timer >= attackInterval)
        {
            timer = 0f;
            DamageEnemiesInRadius();
        }
    }

    private void DamageEnemiesInRadius()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, effectRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damagePerTick);
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, effectRadius);
    }
}