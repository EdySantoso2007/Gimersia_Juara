using UnityEngine;

public class ThornBushSkill : MonoBehaviour
{
    public float effectRadius = 2.8f;
    public float damagePerTick = 12f;
    public float attackInterval = 1.0f;

    private float baseRadius, baseDamage, baseInterval, timer;
    private TreeGrowth plantBase;

    void Awake()
    {
        plantBase = GetComponent<TreeGrowth>();
        baseRadius = effectRadius;
        baseDamage = damagePerTick;
        baseInterval = attackInterval;
    }

    void Start() => ApplyUpgradeStats();

    public void ApplyUpgradeStats()
    {
        int lv = UpgradeManager.Instance != null ? UpgradeManager.Instance.thornBushLevel : 0;
        damagePerTick = baseDamage * (1f + 0.10f * lv);
        effectRadius = baseRadius * (1f + 0.08f * lv);
        attackInterval = Mathf.Max(0.2f, baseInterval * (1f - 0.08f * lv));
    }

    void Update()
    {
        if (plantBase != null && plantBase.isBurning) return;

        timer += Time.deltaTime;
        if (timer >= attackInterval)
        {
            timer = 0f;
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, effectRadius))
            {
                if (hit.CompareTag("Enemy"))
                {
                    EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
                    if (enemy != null) enemy.TakeDamage(damagePerTick);
                }
            }
        }
    }
}