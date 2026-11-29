using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Level & EXP Settings")]
    public int currentLevel = 1;
    public float currentEXP = 0f;
    public float expToNextLevel = 100f;
    public float expMultiplier = 1.25f; // Kebutuhan EXP naik 25% tiap naik level

    [Header("UI References")]
    public Slider expSlider;            // Tarik objek UI Slider EXP ke sini
    public TextMeshProUGUI levelText;   // Teks angka level di pita kuning
    public GameObject upgradePanel;     // Panel Upgrade yang muncul saat naik level

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        UpdateEXPUI();
    }

    public void AddEXP(float amount)
    {
        currentEXP += amount;

        while (currentEXP >= expToNextLevel)
        {
            currentEXP -= expToNextLevel;
            currentLevel++;
            expToNextLevel = Mathf.Round(expToNextLevel * expMultiplier);
            ShowUpgradePanel();
        }

        UpdateEXPUI();
    }

    private void UpdateEXPUI()
    {
        if (expSlider != null)
        {
            expSlider.maxValue = expToNextLevel;
            expSlider.value = currentEXP;
        }

        if (levelText != null)
        {
            levelText.text = currentLevel.ToString();
        }
    }

    public void ShowUpgradePanel()
    {
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(true);
            Time.timeScale = 0f; // Hentikan sementara gerakan Player & musuh saat memilih upgrade
        }
    }

    // Dipasang pada tombol di dalam UpgradePanel untuk menutup panel & melanjutkan game
    public void CloseUpgradePanel()
    {
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }
        Time.timeScale = 1f;
    }
}