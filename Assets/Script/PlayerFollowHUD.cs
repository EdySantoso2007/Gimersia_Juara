using UnityEngine;

public class FollowPlayerHUD : MonoBehaviour
{
    [Header("Target & Offset")]
    public Transform playerTransform;                   // Tarik objek "Player" ke sini
    public Vector3 worldOffset = new Vector3(0f, 1.3f, 0f); // Jarak tinggi bar di atas kepala Player

    private RectTransform rectTransform;
    private Camera mainCam;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        mainCam = Camera.main;
    }

    // Gunakan LateUpdate agar posisi UI diperbarui setelah Player & Cinemachine selesai bergerak
    void LateUpdate()
    {
        if (playerTransform == null || rectTransform == null) return;

        if (mainCam == null)
            mainCam = Camera.main;

        // Ubah posisi dunia di atas kepala Player menjadi posisi piksel di layar
        Vector3 targetWorldPos = playerTransform.position + worldOffset;
        Vector3 screenPos = mainCam.WorldToScreenPoint(targetWorldPos);

        // Sembunyikan jika berada di belakang kamera
        if (screenPos.z < 0f) return;

        rectTransform.position = screenPos;
    }
}