using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health & Reward Settings")]
    public float maxHP = 30f;
    public float expReward = 35f;   // 3 musuh = 105 EXP (langsung naik Level 2)

    private float currentHP;

    void Start()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;

        if (currentHP <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.AddEXP(expReward);
        }

        Destroy(gameObject);
    }
}