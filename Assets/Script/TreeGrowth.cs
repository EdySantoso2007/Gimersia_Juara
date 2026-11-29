using UnityEngine;

public class TreeGrowth : MonoBehaviour
{
    public enum PlantCategory { RegularTree, ThornBush, HealingFlower, Sunflower }

    [Header("Kategori Tanaman (Untuk Upgrade HP)")]
    public PlantCategory plantCategory = PlantCategory.RegularTree;

    [Header("Sprite Tahap Pertumbuhan")]
    public Sprite[] growthSprites;

    [Header("Kecepatan Tumbuh")]
    public float passiveGrowPerSecond = 2f;
    public float waterGrowRate = 0.25f;

    [Header("Pemulihan Tanah Gosong")]
    public int soilHealRadius = 2;
    public float soilHealSpeed = 0.16f;

    [Header("Durability / HP")]
    public float maxHP = 80f;
    public float currentHP;
    public float growthProgress = 0f;
    public float maxGrowth = 100f;
    public bool isFullyGrown = false;
    public bool isBurning = false;

    [Header("Burn Ground Radius")]
    public int burnTileRadius = 1;

    private float baseMaxHP;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseMaxHP = maxHP;
    }

    void Start()
    {
        ApplyGlobalUpgradeStats();
        currentHP = maxHP;
        growthProgress = 0f;
        UpdateGrowthSprite();
    }

    public void ApplyGlobalUpgradeStats()
    {
        if (UpgradeManager.Instance == null) return;

        int lv = 0;
        if (plantCategory == PlantCategory.ThornBush) lv = UpgradeManager.Instance.thornBushLevel;
        else if (plantCategory == PlantCategory.HealingFlower) lv = UpgradeManager.Instance.healingFlowerLevel;
        else if (plantCategory == PlantCategory.Sunflower) lv = UpgradeManager.Instance.sunflowerLevel;

        float prevMax = maxHP;
        maxHP = baseMaxHP * (1f + 0.10f * lv);
        if (maxHP > prevMax) currentHP += (maxHP - prevMax);
    }

    void Update()
    {
        if (!isBurning)
        {
            if (!isFullyGrown) AddGrowth(passiveGrowPerSecond * Time.deltaTime);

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
            spriteRenderer.color = isBurning ? new Color(1f, 0.55f, 0.45f, 1f) : Color.white;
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
        if (!isFullyGrown) AddGrowth(amount * waterGrowRate);
    }

    private void AddGrowth(float amount)
    {
        growthProgress = Mathf.Min(growthProgress + amount, maxGrowth);
        if (growthProgress >= maxGrowth) isFullyGrown = true;
        UpdateGrowthSprite();
    }

    private void UpdateGrowthSprite()
    {
        if (spriteRenderer == null || growthSprites == null || growthSprites.Length == 0) return;
        float ratio = Mathf.Clamp01(growthProgress / maxGrowth);
        int stageIndex = Mathf.Clamp(Mathf.FloorToInt(ratio * growthSprites.Length), 0, growthSprites.Length - 1);
        spriteRenderer.sprite = growthSprites[stageIndex];
    }

    public void BurnTree(float damage)
    {
        isBurning = true;
        currentHP -= damage;
        if (currentHP <= 0f) BurnDown();
    }

    private void BurnDown()
    {
        if (GroundBurnManager.Instance != null)
            GroundBurnManager.Instance.BurnAreaAround(transform.position, burnTileRadius);
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 1f, 0.3f, 0.9f);
        Vector3 cellSize = Vector3.one;
        Vector3 centerPos = transform.position;

        if (GroundBurnManager.Instance != null && GroundBurnManager.Instance.groundTilemap != null)
        {
            var tilemap = GroundBurnManager.Instance.groundTilemap;
            cellSize = tilemap.cellSize;
            centerPos = tilemap.GetCellCenterWorld(tilemap.WorldToCell(transform.position));
        }

        int gridDiameter = (soilHealRadius * 2) + 1;
        Gizmos.DrawWireCube(centerPos, new Vector3(cellSize.x * gridDiameter, cellSize.y * gridDiameter, 0.1f));
    }
}