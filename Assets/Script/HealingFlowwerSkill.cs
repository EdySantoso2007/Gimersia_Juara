using UnityEngine;

public class HealingFlowerSkill : MonoBehaviour
{
    public float effectRadius = 2.8f;
    public float healPerTick = 5f;
    public float healInterval = 1.2f;

    private float baseRadius, baseHeal, baseInterval, timer;
    private TreeGrowth plantBase;

    void Awake()
    {
        plantBase = GetComponent<TreeGrowth>();
        baseRadius = effectRadius;
        baseHeal = healPerTick;
        baseInterval = healInterval;
    }

    void Start() => ApplyUpgradeStats();

    public void ApplyUpgradeStats()
    {
        int lv = UpgradeManager.Instance != null ? UpgradeManager.Instance.healingFlowerLevel : 0;
        healPerTick = baseHeal * (1f + 0.10f * lv);
        effectRadius = baseRadius * (1f + 0.08f * lv);
        healInterval = Mathf.Max(0.2f, baseInterval * (1f - 0.08f * lv));
    }

    void Update()
    {
        if (plantBase != null && plantBase.isBurning) return;

        timer += Time.deltaTime;
        if (timer >= healInterval)
        {
            timer = 0f;
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, effectRadius))
            {
                if (hit.CompareTag("Player"))
                {
                    PlayerHealth hp = hit.GetComponentInParent<PlayerHealth>();
                    if (hp != null) hp.SendMessage("Heal", healPerTick, SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }
}