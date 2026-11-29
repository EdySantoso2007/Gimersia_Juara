using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GroundBurnManager : MonoBehaviour
{
    public static GroundBurnManager Instance;

    [Header("Tilemap & Tile Assets")]
    public Tilemap groundTilemap;           // Tarik objek "Tanah" ke sini
    public TileBase grassTile;              // Isi dengan tiles_0 (rumput hijau)
    public TileBase burnedTile;             // Isi dengan tiles_1 (tanah gosong)

    [Header("Efek Partikel Api di Tanah")]
    public GameObject tileFireEffectPrefab; // Prefab partikel api kecil (TileFireFx)

    // Menyimpan progress pemulihan tiap cell gosong (0 = baru gosong, 1 = pulih jadi hijau)
    private Dictionary<Vector3Int, float> burnedRecoveryProgress = new Dictionary<Vector3Int, float>();
    // Menyimpan objek api aktif di atas cell (hilang saat disiram air)
    private Dictionary<Vector3Int, GameObject> activeFireEffects = new Dictionary<Vector3Int, GameObject>();
    // Menyimpan tile rumput asli sebelum terbakar
    private Dictionary<Vector3Int, TileBase> originalTiles = new Dictionary<Vector3Int, TileBase>();

    void Awake()
    {
        Instance = this;
    }

    public void BurnGroundAt(Vector3 worldPos) => BurnTileAtWorldPos(worldPos);
    public void BurnGroundAt(Vector3 worldPos, int radius) => BurnAreaAround(worldPos, radius);

    public void BurnAreaAround(Vector3 worldCenter, int radius = 1)
    {
        if (groundTilemap == null || burnedTile == null) return;

        Vector3Int centerCell = groundTilemap.WorldToCell(worldCenter);

        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                Vector3Int targetCell = new Vector3Int(centerCell.x + x, centerCell.y + y, centerCell.z);
                BurnSingleCell(targetCell);
            }
        }
    }

    public void BurnTileAtWorldPos(Vector3 worldPos)
    {
        if (groundTilemap == null || burnedTile == null) return;

        Vector3Int cell = groundTilemap.WorldToCell(worldPos);
        BurnSingleCell(cell);
    }

    private void BurnSingleCell(Vector3Int cell)
    {
        if (!groundTilemap.HasTile(cell)) return;

        if (!originalTiles.ContainsKey(cell))
        {
            TileBase currentTile = groundTilemap.GetTile(cell);
            originalTiles[cell] = (currentTile != null && currentTile != burnedTile) ? currentTile : grassTile;
        }

        groundTilemap.SetTile(cell, burnedTile);
        groundTilemap.RefreshTile(cell);

        // Reset progress pemulihan ke 0 karena baru terbakar
        burnedRecoveryProgress[cell] = 0f;

        // Munculkan partikel api aktif jika belum ada
        if (!activeFireEffects.ContainsKey(cell) || activeFireEffects[cell] == null)
        {
            GameObject fireFx = null;
            if (tileFireEffectPrefab != null)
            {
                Vector3 cellCenterWorld = groundTilemap.GetCellCenterWorld(cell);
                fireFx = Instantiate(tileFireEffectPrefab, cellCenterWorld, Quaternion.identity, transform);
            }
            activeFireEffects[cell] = fireFx;
        }
    }

    // Dipanggil oleh Air: memadamkan api saja, tanah tetap gosong sampai ditanami pohon
    public void ExtinguishAreaAround(Vector3 worldPos, int radius = 1)
    {
        if (groundTilemap == null) return;

        Vector3Int centerCell = groundTilemap.WorldToCell(worldPos);

        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                Vector3Int cell = new Vector3Int(centerCell.x + x, centerCell.y + y, centerCell.z);
                if (activeFireEffects.TryGetValue(cell, out GameObject fireFx))
                {
                    if (fireFx != null) Destroy(fireFx);
                    activeFireEffects.Remove(cell);
                }
            }
        }
    }

    // Dipanggil perlahan setiap frame oleh pohon hidup di atas tanah gosong
    public void HealBurnedGroundGradually(Vector3 treeWorldPos, int radius, float healDelta)
    {
        if (groundTilemap == null) return;

        Vector3Int centerCell = groundTilemap.WorldToCell(treeWorldPos);

        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                Vector3Int cell = new Vector3Int(centerCell.x + x, centerCell.y + y, centerCell.z);

                // Hanya memulihkan petak gosong yang apinya sudah padam
                if (!burnedRecoveryProgress.ContainsKey(cell)) continue;
                if (activeFireEffects.ContainsKey(cell)) continue;

                // Petak yang lebih dekat dengan batang pohon pulih lebih dulu
                float distanceFactor = 1f / (1f + Mathf.Abs(x) + Mathf.Abs(y));
                burnedRecoveryProgress[cell] += healDelta * distanceFactor;

                if (burnedRecoveryProgress[cell] >= 1f)
                {
                    RestoreCellToGrass(cell);
                }
            }
        }
    }

    private void RestoreCellToGrass(Vector3Int cell)
    {
        TileBase tileToRestore = originalTiles.TryGetValue(cell, out TileBase saved) && saved != null ? saved : grassTile;
        if (tileToRestore != null)
        {
            groundTilemap.SetTile(cell, tileToRestore);
            groundTilemap.RefreshTile(cell);
        }

        burnedRecoveryProgress.Remove(cell);
        originalTiles.Remove(cell);
    }

    // Mengecek apakah masih ada api menyala (menghalangi penanaman sebelum disiram)
    public bool HasActiveFire(Vector3 worldPos, int checkRadius = 1)
    {
        if (groundTilemap == null) return false;

        Vector3Int centerCell = groundTilemap.WorldToCell(worldPos);

        for (int x = -checkRadius; x <= checkRadius; x++)
        {
            for (int y = -checkRadius; y <= checkRadius; y++)
            {
                Vector3Int checkCell = new Vector3Int(centerCell.x + x, centerCell.y + y, centerCell.z);
                if (activeFireEffects.ContainsKey(checkCell))
                {
                    return true;
                }
            }
        }

        return false;
    }
}