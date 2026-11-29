using UnityEngine;

public class TreeGrowth : MonoBehaviour
{
    [Header("Sprite Tahap Pertumbuhan (Opsional untuk Tanaman Skill)")]
    public Sprite[] growthSprites;          // Pohon isi 4 sprite; tanaman skill boleh dikosongkan / isi 1

    [Header("Kecepatan Tumbuh")]
    public float passiveGrowPerSecond = 2f;
    public float waterGrowRate = 0.25f;

    [Header("Pemulihan Tanah Gosong (Pohon Cepat, Tanaman Skill Lambat)")]
    public int soilHealRadius = 2;          // Pohon: 2 | Tanaman Skill: 1
    public float soilHealSpeed = 0.16f;     // Pohon: 0.16 (cepat) | Tanaman Skill: 0.04 (lama)

    [Header("Durability / HP (Pohon Kuat, Tanaman Skill Rapuh)")]
    public float maxHP = 80f;               // Pohon: 80 | Tanaman Skill: 25
    public float currentHP;
    public float growthProgress = 0f;
    public float maxGrowth = 100f;
    public bool isFullyGrown = false;
    public bool isBurning = false;

    [Header("Burn Ground Radius")]
    public int burnTileRadius = 1;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        currentHP = maxHP;
        growthProgress = 0f;
        UpdateGrowthSprite();
    }

    void Update()
    {
        if (!isBurning)
        {
            if (!isFullyGrown)
            {
                AddGrowth(passiveGrowPerSecond * Time.deltaTime);
            }

            if (GroundBurnManager.Instance != null)
            {
                GroundBurnManager.Instance.HealBurnedGroundGradually(
                    transform.position,
                    soilHealRadius,
                    soilHealSpeed * Time.deltaTime
                );
            }
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = isBurning ? new Color(1f, 0.55f, 0.45f, 1f) : Color.white;
        }
    }

    public void WaterPlant(float amount) => WaterTree(amount);
    public void WaterPlant() => WaterTree(5f);

    public void WaterTree(float amount)
    {
        if (isBurning)
        {
            isBurning = false;
            return;
        }

        currentHP = Mathf.Min(currentHP + (amount * 0.2f), maxHP);

        if (!isFullyGrown)
        {
            AddGrowth(amount * waterGrowRate);
        }
    }

    private void AddGrowth(float amount)
    {
        growthProgress = Mathf.Min(growthProgress + amount, maxGrowth);

        if (growthProgress >= maxGrowth)
        {
            isFullyGrown = true;
        }

        UpdateGrowthSprite();
    }

    private void UpdateGrowthSprite()
    {
        if (spriteRenderer == null || growthSprites == null || growthSprites.Length == 0)
            return;

        float ratio = Mathf.Clamp01(growthProgress / maxGrowth);
        int stageIndex = Mathf.FloorToInt(ratio * growthSprites.Length);
        stageIndex = Mathf.Clamp(stageIndex, 0, growthSprites.Length - 1);

        spriteRenderer.sprite = growthSprites[stageIndex];
    }

    public void BurnTree(float damage)
    {
        isBurning = true;
        currentHP -= damage;

        if (currentHP <= 0f)
        {
            BurnDown();
        }
    }

    private void BurnDown()
    {
        if (GroundBurnManager.Instance != null)
        {
            GroundBurnManager.Instance.BurnAreaAround(transform.position, burnTileRadius);
        }

        Destroy(gameObject);
    }
}