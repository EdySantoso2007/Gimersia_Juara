using UnityEngine;

public class SunflowerSkill : MonoBehaviour
{
    public float effectRadius = 3.0f;
    public float expBonusPerTick = 8f;
    public float expInterval = 1.0f;

    private float baseRadius, baseExp, sunlightPulseBonus, timer;
    private TreeGrowth plantBase;

    void Awake()
    {
        plantBase = GetComponent<TreeGrowth>();
        baseRadius = effectRadius;
        baseExp = expBonusPerTick;
    }

    void Start() => ApplyUpgradeStats();

    public void ApplyUpgradeStats()
    {
        int lv = UpgradeManager.Instance != null ? UpgradeManager.Instance.sunflowerLevel : 0;
        expBonusPerTick = baseExp * (1f + 0.05f * lv);
        effectRadius = baseRadius * (1f + 0.08f * lv);
        sunlightPulseBonus = 0.01f * lv; // +1% s/d +5% bonus pulse
    }

    void Update()
    {
        if (plantBase != null && plantBase.isBurning) return;

        timer += Time.deltaTime;
        if (timer >= expInterval)
        {
            timer = 0f;
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, effectRadius))
            {
                if (hit.CompareTag("Player"))
                {
                    float totalExp = expBonusPerTick * (1f + sunlightPulseBonus);
                    if (LevelManager.Instance != null)
                        LevelManager.Instance.SendMessage("AddExp", totalExp, SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }
}