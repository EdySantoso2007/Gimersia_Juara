using UnityEngine;

public class TreeGrowth : MonoBehaviour
{
    [Header("Growth Settings")]
    public float totalGrowTime = 10f;
    public float startScaleMultiplier = 0.25f;
    public bool isFullyGrown = false;

    [Header("Fire & Health Settings")]
    public float maxTreeHP = 50f;
    public float burnDamagePerSecond = 8f;
    public bool isBurning = false;

    [Header("Visual Feedback")]
    public Color growingColor = new Color(0.85f, 1f, 0.85f);
    public Color grownColor = Color.white;
    public Color burningColor = new Color(1f, 0.45f, 0.2f); // Warna oranye kemerahan saat terbakar

    private float currentGrowTime = 0f;
    private float currentTreeHP;
    private float fireExtinguishMeter = 0f; // Butuh beberapa percikan air untuk memadamkan api
    private Vector3 targetScale;
    private Vector3 initialScale;
    private SpriteRenderer spriteRenderer;
    private PlantingPlot parentPlot;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        targetScale = transform.localScale;
        initialScale = targetScale * startScaleMultiplier;
        currentTreeHP = maxTreeHP;

        transform.localScale = initialScale;
        UpdateTreeColor();
    }

    void Update()
    {
        // 1. Proses Pertumbuhan
        if (!isFullyGrown && !isBurning)
        {
            currentGrowTime += Time.deltaTime;
            UpdateGrowthProgress();
        }

        // 2. Proses Terbakar
        if (isBurning)
        {
            currentTreeHP -= burnDamagePerSecond * Time.deltaTime;
            if (currentTreeHP <= 0f)
            {
                BurnDown();
            }
        }
    }

    // Dipanggil oleh partikel Api saat mengenai pohon
    public void Ignite()
    {
        if (isBurning) return;

        isBurning = true;
        fireExtinguishMeter = 1f; // Butuh 1 poin air untuk padam
        UpdateTreeColor();
    }

    // Dipanggil oleh partikel Air (atau peluru air) saat mengenai pohon
    public void WaterPlant(float waterAmount)
    {
        // Jika pohon sedang terbakar, air memadamkan apinya dulu
        if (isBurning)
        {
            fireExtinguishMeter -= waterAmount;
            if (fireExtinguishMeter <= 0f)
            {
                isBurning = false;
                fireExtinguishMeter = 0f;
                UpdateTreeColor();
            }
            return;
        }

        // Jika aman dari api dan belum dewasa, air mempercepat pertumbuhan
        if (!isFullyGrown)
        {
            currentGrowTime += waterAmount;
            UpdateGrowthProgress();
        }
    }

    private void UpdateGrowthProgress()
    {
        float progress = Mathf.Clamp01(currentGrowTime / totalGrowTime);
        transform.localScale = Vector3.Lerp(initialScale, targetScale, progress);

        if (progress >= 1f)
        {
            isFullyGrown = true;
            transform.localScale = targetScale;
            UpdateTreeColor();
        }
    }

    private void UpdateTreeColor()
    {
        if (spriteRenderer == null) return;

        if (isBurning)
            spriteRenderer.color = burningColor;
        else if (isFullyGrown)
            spriteRenderer.color = grownColor;
        else
            spriteRenderer.color = growingColor;
    }

    private void BurnDown()
    {
        // Kosongkan kembali petak lahan agar bisa ditanami ulang nanti
        PlantingPlot[] plots = FindObjectsByType<PlantingPlot>(FindObjectsSortMode.None);
        foreach (PlantingPlot plot in plots)
        {
            if (Vector2.Distance(plot.transform.position, transform.position) < 0.5f)
            {
                plot.ClearPlot();
                break;
            }
        }

        Destroy(gameObject);
    }
}