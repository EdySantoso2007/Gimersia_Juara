using System.Collections.Generic;
using UnityEngine;

public class LeafBoomerangWeapon : MonoBehaviour
{
    public GameObject boomerangPrefab;

    [Header("Pengaturan Orbit (Awalnya 2 Boomerang)")]
    public int boomerangCount = 2;
    public float orbitRadius = 2.2f;
    public float orbitSpeed = 180f;
    public float damage = 15f;

    private int baseCount;
    private float baseRadius, baseSpeed, baseDamage, currentAngle;
    private List<Transform> activeBoomerangs = new List<Transform>();

    void Awake()
    {
        baseCount = boomerangCount;
        baseRadius = orbitRadius;
        baseSpeed = orbitSpeed;
        baseDamage = damage;
    }

    void Start() => SpawnOrbitBoomerangs();

    public void SetUpgradeLevel(int lv)
    {
        // Lv 1, 3, 5 menambah +1 bumerang (2 -> 3 -> 3 -> 4 -> 4 -> 5) & memperluas orbit
        int extraLeaves = (lv + 1) / 2;
        boomerangCount = baseCount + extraLeaves;
        damage = baseDamage * (1f + 0.10f * lv);
        orbitSpeed = baseSpeed * (1f + 0.10f * lv);
        orbitRadius = baseRadius * (1f + 0.12f * lv);

        SpawnOrbitBoomerangs();
    }

    public void SpawnOrbitBoomerangs()
    {
        foreach (Transform b in activeBoomerangs)
            if (b != null) Destroy(b.gameObject);
        activeBoomerangs.Clear();

        if (boomerangPrefab == null) return;

        for (int i = 0; i < boomerangCount; i++)
        {
            GameObject obj = Instantiate(boomerangPrefab, transform.position, Quaternion.identity);
            LeafBoomerangProjectile proj = obj.GetComponent<LeafBoomerangProjectile>();
            if (proj != null) proj.SetDamage(damage);
            activeBoomerangs.Add(obj.transform);
        }
    }

    void Update()
    {
        if (activeBoomerangs.Count == 0) return;

        currentAngle = (currentAngle + orbitSpeed * Time.deltaTime) % 360f;
        float angleStep = 360f / activeBoomerangs.Count;

        for (int i = 0; i < activeBoomerangs.Count; i++)
        {
            if (activeBoomerangs[i] == null) continue;
            float rad = (currentAngle + angleStep * i) * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * orbitRadius;
            activeBoomerangs[i].position = new Vector3(transform.position.x + offset.x, transform.position.y + offset.y, 0f);
        }
    }
}