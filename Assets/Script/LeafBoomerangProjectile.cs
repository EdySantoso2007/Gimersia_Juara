using System.Collections.Generic;
using UnityEngine;

public class LeafBoomerangProjectile : MonoBehaviour
{
    [Header("Visual Spin & Hit Cooldown")]
    public float spinSpeed = 720f;
    public float hitCooldownPerEnemy = 0.5f; // Jeda agar musuh yang sama tidak kena 60x per detik

    private float damage;
    private Dictionary<EnemyHealth, float> lastHitTimes = new Dictionary<EnemyHealth, float>();

    public void SetDamage(float damageAmount)
    {
        damage = damageAmount;
    }

    void Update()
    {
        // Bumerang berputar pada porosnya sendiri sambil mengorbit Player
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy == null) return;

        if (lastHitTimes.TryGetValue(enemy, out float lastTime))
        {
            if (Time.time - lastTime < hitCooldownPerEnemy) return;
        }

        lastHitTimes[enemy] = Time.time;
        enemy.TakeDamage(damage);
    }
}