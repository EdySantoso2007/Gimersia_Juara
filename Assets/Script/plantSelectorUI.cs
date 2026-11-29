using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlantSelectorUI : MonoBehaviour
{
    public static PlantSelectorUI Instance;

    [Header("Panel Slide Settings (Anchor Middle-Left)")]
    public RectTransform plantPanel;        // WAJIB diisi objek "Plant Panel"
    public float hiddenPosX = -100f;        // Sembunyi di luar tepi kiri layar
    public float visiblePosX = 65f;         // Muncul di dalam tepi kiri layar
    public float slideSpeed = 12f;

    [Header("Slot Pilihan (Urut Atas ke Bawah)")]
    public RectTransform[] plantSlots;      // Isi: Image, Image (1), Image (2)
    public RectTransform selectionFrame;    // Bingkai oranye (bar2_12) di dalam Plant Panel

    [Header("Data Tanaman")]
    public string[] plantNames = { "Plant 1", "Plant 2", "Plant 3" };
    public GameObject[] plantPrefabs;

    public int SelectedPlantIndex { get; private set; } = 0;
    public bool IsMenuOpen { get; private set; } = false;

    private int currentHighlightIndex = 0;
    private float fixedPosY;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (plantPanel != null)
        {
            fixedPosY = plantPanel.anchoredPosition.y;
            plantPanel.anchoredPosition = new Vector2(hiddenPosX, fixedPosY);
        }

        currentHighlightIndex = SelectedPlantIndex;
        UpdateHighlightVisual();
    }

    void Update()
    {
        if (Keyboard.current == null || plantPanel == null) return;

        // Tekan Q: buka panel atau geser pilihan ke bawah
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (!IsMenuOpen)
            {
                IsMenuOpen = true;
                currentHighlightIndex = SelectedPlantIndex;
            }
            else if (plantSlots != null && plantSlots.Length > 0)
            {
                currentHighlightIndex = (currentHighlightIndex + 1) % plantSlots.Length;
            }

            UpdateHighlightVisual();
        }

        // Tekan E: konfirmasi pilihan & geser panel kembali keluar ke kiri
        if (IsMenuOpen && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SelectedPlantIndex = currentHighlightIndex;
            IsMenuOpen = false;
        }

        // Geser halus keluar/masuk tepi kiri layar
        float targetX = IsMenuOpen ? visiblePosX : hiddenPosX;
        plantPanel.anchoredPosition = Vector2.Lerp(
            plantPanel.anchoredPosition,
            new Vector2(targetX, fixedPosY),
            Time.unscaledDeltaTime * slideSpeed
        );
    }

    private void UpdateHighlightVisual()
    {
        if (plantSlots == null || plantSlots.Length == 0) return;

        for (int i = 0; i < plantSlots.Length; i++)
        {
            if (plantSlots[i] == null) continue;

            bool isSelected = (i == currentHighlightIndex);
            plantSlots[i].localScale = isSelected ? Vector3.one * 1.12f : Vector3.one;

            // Jika pakai komponen Outline pada tiap slot, otomatis nyala saat dipilih
            Outline outline = plantSlots[i].GetComponent<Outline>();
            if (outline != null)
                outline.enabled = isSelected;

            // Pindahkan bingkai marker tepat ke posisi slot yang dipilih
            if (isSelected && selectionFrame != null)
            {
                selectionFrame.anchoredPosition = plantSlots[i].anchoredPosition;
            }
        }
    }

    public GameObject GetSelectedPlantPrefab()
    {
        if (plantPrefabs != null && SelectedPlantIndex < plantPrefabs.Length)
            return plantPrefabs[SelectedPlantIndex];
        return null;
    }
}