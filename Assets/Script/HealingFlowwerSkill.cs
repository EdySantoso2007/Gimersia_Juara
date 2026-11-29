using UnityEngine;

public class HealingFlowerSkill : MonoBehaviour
{
    [Header("Defensive Skill Settings")]
    public float effectRadius = 2.8f;
    public float healPerTick = 5f;
    public float healInterval = 1.2f;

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
        if (timer >= healInterval)
        {
            timer = 0f;
            HealPlayerInRadius();
        }
    }

    private void HealPlayerInRadius()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, effectRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                PlayerHealth playerHealth = hit.GetComponentInParent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.SendMessage("Heal", healPerTick, SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.3f, 1f, 0.4f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, effectRadius);
    }
}