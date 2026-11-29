using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Efek Mengembang (Hover Scale)")]
    public float hoverScaleMultiplier = 1.12f;  // Membesar 12% saat kursor masuk
    public float scaleSpeed = 14f;

    [Header("Suara UI")]
    public bool playHoverSound = true;
    public bool playClickSound = true;

    private Vector3 originalScale;
    private Vector3 targetScale;
    private Button button;

    void Awake()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
        button = GetComponent<Button>();
    }

    void OnEnable()
    {
        // Reset ukuran setiap kali panel baru dibuka
        transform.localScale = originalScale;
        targetScale = originalScale;
    }

    void Update()
    {
        // Pakai unscaledDeltaTime agar animasi tetap mulus saat Time.timeScale = 0 (Upgrade Panel)
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.unscaledDeltaTime * scaleSpeed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;

        targetScale = originalScale * hoverScaleMultiplier;

        if (playHoverSound && AudioManager.Instance != null)
            AudioManager.Instance.PlayUIHover();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;

        if (playClickSound && AudioManager.Instance != null)
            AudioManager.Instance.PlayUIClick();
    }
}