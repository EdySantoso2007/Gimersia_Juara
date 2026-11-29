using UnityEngine;

public class AcornBullet : MonoBehaviour
{
    private Vector2 moveDirection;
    private float speed;
    private float damage;
    private float maxLifetime = 3f;

    public void Initialize(Vector2 direction, float bulletSpeed, float bulletDamage)
    {
        moveDirection = direction.normalized;
        speed = bulletSpeed;
        damage = bulletDamage;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Destroy(gameObject, maxLifetime);
    }

    void Update()
    {
        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}