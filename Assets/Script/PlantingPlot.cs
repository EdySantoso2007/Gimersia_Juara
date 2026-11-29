using UnityEngine;

public class PlantingPlot : MonoBehaviour
{
    [Header("Planting Settings")]
    public GameObject defaultTreePrefab;    // Cadangan jika PlantSelectorUI belum terpasang
    public int checkFireRadius = 1;

    private GameObject currentTree;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TryPlantSelected();
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TryPlantSelected();
        }
    }

    private void TryPlantSelected()
    {
        // Tunggu sampai menu pemilihan tanaman ditutup dengan tombol E
        if (PlantSelectorUI.Instance != null && PlantSelectorUI.Instance.IsMenuOpen)
            return;

        // Jangan menanam jika plot masih terisi tanaman yang hidup
        if (currentTree != null)
            return;

        // Jangan menanam jika masih ada api menyala di sekitar plot
        if (GroundBurnManager.Instance != null && GroundBurnManager.Instance.HasActiveFire(transform.position, checkFireRadius))
            return;

        // Ambil prefab tanaman yang sudah dikonfirmasi dari UI
        GameObject prefabToPlant = null;
        if (PlantSelectorUI.Instance != null)
        {
            prefabToPlant = PlantSelectorUI.Instance.GetSelectedPlantPrefab();
        }

        if (prefabToPlant == null)
        {
            prefabToPlant = defaultTreePrefab;
        }

        if (prefabToPlant != null)
        {
            currentTree = Instantiate(prefabToPlant, transform.position, Quaternion.identity);
        }
    }
}