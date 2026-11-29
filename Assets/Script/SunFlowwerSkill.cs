using UnityEngine;

public class SunflowerSkill : MonoBehaviour
{
    [Header("Utility Skill Settings")]
    public float effectRadius = 3.0f;
    public float expBonusPerTick = 8f;
    public float expInterval = 1.0f;

    private float timer;
    private TreeGrowth plantBase;

    void Awake()
    {
        plantBase = GetComponent<TreeGrowth>();
    }

    void Update()
    {
        if (plantBase != null && plantBase.isBurning) return;

        timer += Time.deltaTime;
        if (timer >= expInterval)
        {
            timer = 0f;
            GrantExpInRadius();
        }
    }

    private void GrantExpInRadius()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, effectRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player") && LevelManager.Instance != null)
            {
                LevelManager.Instance.SendMessage("AddExp", expBonusPerTick, SendMessageOptions.DontRequireReceiver);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.9f, 0.2f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, effectRadius);
    }
}