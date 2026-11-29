using UnityEngine;

public class PlantingPlot : MonoBehaviour
{
    [Header("Planting Settings")]
    public GameObject defaultTreePrefab;    // Tarik Prefab "Tree" ke sini
    public int checkFireRadius = 1;         // Cek apakah masih ada api menyala di sekitar plot

    private GameObject currentTree;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TryPlantTree();
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TryPlantTree();
        }
    }

    private void TryPlantTree()
    {
        if (PlantSelectorUI.Instance != null && PlantSelectorUI.Instance.IsMenuOpen)
            return;

        if (currentTree != null)
            return;

        // Boleh menanam di tanah gosong, asalkan api aktifnya sudah dipadamkan dengan air
        if (GroundBurnManager.Instance != null && GroundBurnManager.Instance.HasActiveFire(transform.position, checkFireRadius))
            return;

        GameObject prefabToPlant = defaultTreePrefab;
        if (PlantSelectorUI.Instance != null && PlantSelectorUI.Instance.GetSelectedPlantPrefab() != null)
        {
            prefabToPlant = PlantSelectorUI.Instance.GetSelectedPlantPrefab();
        }

        if (prefabToPlant != null)
        {
            currentTree = Instantiate(prefabToPlant, transform.position, Quaternion.identity);
        }
    }
}