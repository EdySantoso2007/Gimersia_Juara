using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlantSelectorUI : MonoBehaviour
{
    public static PlantSelectorUI Instance;

    [Header("Panel Slide Settings (Anchor Middle-Left)")]
    public RectTransform plantPanel;
    public float hiddenPosX = -180f;
    public float visiblePosX = 65f;
    public float slideSpeed = 12f;

    [Header("Slot Pilihan (Urut Atas ke Bawah: 4 Slot)")]
    public RectTransform[] plantSlots;      // Isi 4 objek slot: Tree, Thorn Bush, Healing Flower, Sunflower
    public Image[] slotBorders;             // Isi 4 Image Border milik masing-masing slot

    [Header("Sprite Border Pilihan")]
    public Sprite selectedGoldBorder;       // Tarik sprite border emas ke sini
    public Sprite unselectedGreyBorder;     // Tarik sprite border abu-abu ke sini

    [Header("Data Prefab Tanaman (Urut Sesuai Slot)")]
    public string[] plantNames = { "Tree", "Thorn Bush", "Healing Flower", "Sunflower" };
    public GameObject[] plantPrefabs;       // Element 0: Tree, 1: Thorn Bush, 2: Healing Flower, 3: Sunflower

    private int currentHighlightIndex = 0;
    private int confirmedPlantIndex = 0;
    private bool isMenuOpen = false;

    public bool IsMenuOpen => isMenuOpen;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (plantPanel != null)
        {
            Vector2 pos = plantPanel.anchoredPosition;
            pos.x = hiddenPosX;
            plantPanel.anchoredPosition = pos;
        }

        UpdateBorderVisuals();
    }

    void Update()
    {
        if (Keyboard.current != null)
        {
            // Tombol Q: Buka panel jika tertutup, atau geser pilihan ke bawah
            if (Keyboard.current.qKey.wasPressedThisFrame)
            {
                if (!isMenuOpen)
                {
                    isMenuOpen = true;
                    currentHighlightIndex = confirmedPlantIndex;
                }
                else
                {
                    currentHighlightIndex = (currentHighlightIndex + 1) % plantSlots.Length;
                }

                UpdateBorderVisuals();
            }

            // Tombol E: Konfirmasi pilihan & tutup panel
            if (isMenuOpen && Keyboard.current.eKey.wasPressedThisFrame)
            {
                confirmedPlantIndex = currentHighlightIndex;
                isMenuOpen = false;
                UpdateBorderVisuals();
            }
        }

        // Animasi geser halus
        if (plantPanel != null)
        {
            float targetX = isMenuOpen ? visiblePosX : hiddenPosX;
            Vector2 pos = plantPanel.anchoredPosition;
            pos.x = Mathf.Lerp(pos.x, targetX, Time.unscaledDeltaTime * slideSpeed);
            plantPanel.anchoredPosition = pos;
        }
    }

    private void UpdateBorderVisuals()
    {
        if (slotBorders == null || slotBorders.Length == 0) return;

        int activeIndex = isMenuOpen ? currentHighlightIndex : confirmedPlantIndex;

        for (int i = 0; i < slotBorders.Length; i++)
        {
            if (slotBorders[i] == null) continue;

            bool isSelected = (i == activeIndex);
            if (isSelected && selectedGoldBorder != null)
            {
                slotBorders[i].sprite = selectedGoldBorder;
            }
            else if (!isSelected && unselectedGreyBorder != null)
            {
                slotBorders[i].sprite = unselectedGreyBorder;
            }
        }
    }

    public GameObject GetSelectedPlantPrefab()
    {
        if (plantPrefabs == null || plantPrefabs.Length == 0) return null;
        int safeIndex = Mathf.Clamp(confirmedPlantIndex, 0, plantPrefabs.Length - 1);
        return plantPrefabs[safeIndex];
    }
}