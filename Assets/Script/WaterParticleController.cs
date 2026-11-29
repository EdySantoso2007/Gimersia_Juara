using UnityEngine;

public class WaterParticleController : MonoBehaviour
{
    [Header("Water Spray Stats")]
    public float damagePerHit = 3f;         // Damage per percikan air ke musuh
    public float waterPowerPerHit = 0.25f;  // Kekuatan menyiram/memadamkan pohon per percikan
    public float groundRestoreInterval = 0.15f;

    private ParticleSystem ps;
    private ParticleSystem.Particle[] particles;
    private float restoreTimer;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        particles = new ParticleSystem.Particle[ps.main.maxParticles];
    }

    void Update()
    {
        if (GroundBurnManager.Instance == null || ps == null) return;

        // Pulihkan tanah cokelat terbakar menjadi hijau saat terkena semburan air
        restoreTimer += Time.deltaTime;
        if (restoreTimer >= groundRestoreInterval)
        {
            restoreTimer = 0f;
            int count = ps.GetParticles(particles);
            bool isWorldSpace = ps.main.simulationSpace == ParticleSystemSimulationSpace.World;

            for (int i = 0; i < count; i += 3) // Cek tiap 3 partikel agar ringan di performa
            {
                Vector3 worldPos = isWorldSpace
                    ? particles[i].position
                    : transform.TransformPoint(particles[i].position);

                GroundBurnManager.Instance.RestoreGroundAt(worldPos);
            }
        }
    }

    void OnParticleCollision(GameObject other)
    {
        // 1. Menyerang musuh
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damagePerHit);
            }
            return;
        }

        // 2. Memadamkan api atau mempercepat pertumbuhan pohon
        TreeGrowth tree = other.GetComponent<TreeGrowth>();
        if (tree != null)
        {
            tree.WaterPlant(waterPowerPerHit);
        }
    }
}