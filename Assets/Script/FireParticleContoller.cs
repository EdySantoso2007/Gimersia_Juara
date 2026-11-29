using UnityEngine;

public class FireParticleController : MonoBehaviour
{
    [Header("Fire Spray Stats")]
    public float damageToPlayer = 10f;
    public float groundBurnInterval = 0.15f;

    private ParticleSystem ps;
    private ParticleSystem.Particle[] particles;
    private float burnTimer;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        particles = new ParticleSystem.Particle[ps.main.maxParticles];
    }

    void Update()
    {
        if (GroundBurnManager.Instance == null || ps == null) return;

        // Ubah rumput hijau di bawah semburan api menjadi tanah cokelat
        burnTimer += Time.deltaTime;
        if (burnTimer >= groundBurnInterval)
        {
            burnTimer = 0f;
            int count = ps.GetParticles(particles);
            bool isWorldSpace = ps.main.simulationSpace == ParticleSystemSimulationSpace.World;

            for (int i = 0; i < count; i += 3)
            {
                Vector3 worldPos = isWorldSpace
                    ? particles[i].position
                    : transform.TransformPoint(particles[i].position);

                GroundBurnManager.Instance.BurnGroundAt(worldPos);
            }
        }
    }

    void OnParticleCollision(GameObject other)
    {
        // 1. Melukai Player
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageToPlayer);
            }
            return;
        }

        // 2. Membakar pohon
        TreeGrowth tree = other.GetComponent<TreeGrowth>();
        if (tree != null)
        {
            tree.Ignite();
        }
    }
}