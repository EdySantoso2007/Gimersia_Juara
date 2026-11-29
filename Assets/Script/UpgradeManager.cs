using UnityEngine;

public enum UpgradeType
{
    WaterHose,
    LeafBoomerang,
    AcornShooter,
    ThornBush,
    HealingFlower,
    Sunflower,
    Support
}

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    public const int MAX_LEVEL = 5;

    [Header("Level Saat Ini (0 - 5)")]
    public int waterHoseLevel = 0;
    public int leafBoomerangLevel = 0;
    public int acornShooterLevel = 0;
    public int thornBushLevel = 0;
    public int healingFlowerLevel = 0;
    public int sunflowerLevel = 0;
    public int supportLevel = 0;

    [Header("Referensi Senjata & Player")]
    public WaterParticleController waterHose;
    public LeafBoomerangWeapon leafBoomerang;
    public AutoWeapon autoWeapon;
    public GameObject playerObject;

    [Header("Base Support Stats (Isi Sesuai Nilai Awal Player)")]
    public float baseMoveSpeed = 5f;
    public float baseMaxHP = 100f;
    public float basePickupRadius = 1.5f;
    public float expGainMultiplier = 1f;

    void Awake()
    {
        Instance = this;
    }

    public int GetLevel(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.WaterHose: return waterHoseLevel;
            case UpgradeType.LeafBoomerang: return leafBoomerangLevel;
            case UpgradeType.AcornShooter: return acornShooterLevel;
            case UpgradeType.ThornBush: return thornBushLevel;
            case UpgradeType.HealingFlower: return healingFlowerLevel;
            case UpgradeType.Sunflower: return sunflowerLevel;
            case UpgradeType.Support: return supportLevel;
            default: return 0;
        }
    }

    public bool IsMaxLevel(UpgradeType type) => GetLevel(type) >= MAX_LEVEL;

    public void ApplyUpgrade(UpgradeType type)
    {
        if (IsMaxLevel(type)) return;

        switch (type)
        {
            case UpgradeType.WaterHose:
                waterHoseLevel++;
                if (waterHose != null) waterHose.SetUpgradeLevel(waterHoseLevel);
                break;

            case UpgradeType.LeafBoomerang:
                leafBoomerangLevel++;
                if (leafBoomerang != null) leafBoomerang.SetUpgradeLevel(leafBoomerangLevel);
                break;

            case UpgradeType.AcornShooter:
                acornShooterLevel++;
                if (autoWeapon != null) autoWeapon.SetAcornLevel(acornShooterLevel);
                break;

            case UpgradeType.ThornBush:
                thornBushLevel++;
                RefreshAllActivePlants();
                break;

            case UpgradeType.HealingFlower:
                healingFlowerLevel++;
                RefreshAllActivePlants();
                break;

            case UpgradeType.Sunflower:
                sunflowerLevel++;
                RefreshAllActivePlants();
                break;

            case UpgradeType.Support:
                supportLevel++;
                ApplySupportStats();
                break;
        }
    }

    private void RefreshAllActivePlants()
    {
        foreach (var plant in FindObjectsByType<TreeGrowth>(FindObjectsSortMode.None))
            plant.ApplyGlobalUpgradeStats();

        foreach (var thorn in FindObjectsByType<ThornBushSkill>(FindObjectsSortMode.None))
            thorn.ApplyUpgradeStats();

        foreach (var heal in FindObjectsByType<HealingFlowerSkill>(FindObjectsSortMode.None))
            heal.ApplyUpgradeStats();

        foreach (var sun in FindObjectsByType<SunflowerSkill>(FindObjectsSortMode.None))
            sun.ApplyUpgradeStats();
    }

    private void ApplySupportStats()
    {
        // Support: Move Speed +4%/lv, Max HP +10/lv, Pickup Radius +15%/lv, EXP Gain +5%/lv
        float newSpeed = baseMoveSpeed * (1f + 0.04f * supportLevel);
        float newMaxHP = baseMaxHP + (10f * supportLevel);
        float newPickupRadius = basePickupRadius * (1f + 0.15f * supportLevel);
        expGainMultiplier = 1f + (0.05f * supportLevel);

        if (playerObject != null)
        {
            // Mengirim update ke script PlayerMovement / PlayerHealth / magnet pickup jika ada
            playerObject.SendMessage("SetMoveSpeed", newSpeed, SendMessageOptions.DontRequireReceiver);
            playerObject.SendMessage("SetMaxHP", newMaxHP, SendMessageOptions.DontRequireReceiver);
            playerObject.SendMessage("SetPickupRadius", newPickupRadius, SendMessageOptions.DontRequireReceiver);
        }
    }

    public string GetNextLevelDescription(UpgradeType type)
    {
        int nextLv = GetLevel(type) + 1;
        if (nextLv > MAX_LEVEL) return "MAX LEVEL";

        switch (type)
        {
            case UpgradeType.WaterHose:
                return $"Water Hose (Lv {nextLv}/5)\n" +
                       $"• Damage +{10 * nextLv}%\n" +
                       $"• Range, Rate & Spread +{8 * nextLv}%";

            case UpgradeType.LeafBoomerang:
                string extraLeaf = (nextLv == 1 || nextLv == 3 || nextLv == 5) ? "\n• +1 Extra Leaf & +1 Piercing" : "";
                return $"Leaf Boomerang (Lv {nextLv}/5)\n" +
                       $"• Damage & Speed +{10 * nextLv}%" + extraLeaf;

            case UpgradeType.AcornShooter:
                string extraAcorn = (nextLv == 1 || nextLv == 3 || nextLv == 5) ? "\n• +1 Extra Acorn" : "";
                return $"Acorn Shooter (Lv {nextLv}/5)\n" +
                       $"• Damage +{10 * nextLv}% | Rate +{8 * nextLv}%\n" +
                       $"• Crit Chance +{3 * nextLv}%" + extraAcorn;

            case UpgradeType.ThornBush:
                return $"Thorn Bush (Lv {nextLv}/5)\n" +
                       $"• Damage & HP +{10 * nextLv}%\n" +
                       $"• Radius +{8 * nextLv}% | Interval -{8 * nextLv}%";

            case UpgradeType.HealingFlower:
                return $"Healing Flower (Lv {nextLv}/5)\n" +
                       $"• Heal & HP +{10 * nextLv}%\n" +
                       $"• Radius +{8 * nextLv}% | Interval -{8 * nextLv}%";

            case UpgradeType.Sunflower:
                return $"Sunflower (Lv {nextLv}/5)\n" +
                       $"• EXP +{5 * nextLv}% | Pulse +{1 * nextLv}%\n" +
                       $"• Radius +{8 * nextLv}% | HP +{10 * nextLv}%";

            case UpgradeType.Support:
                return $"Support (Lv {nextLv}/5)\n" +
                       $"• Move Speed +{4 * nextLv}% | Max HP +{10 * nextLv}\n" +
                       $"• Pickup +{15 * nextLv}% | EXP +{5 * nextLv}%";

            default:
                return "";
        }
    }
}