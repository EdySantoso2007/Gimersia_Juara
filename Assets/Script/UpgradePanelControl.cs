using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradePanelController : MonoBehaviour
{
    [System.Serializable]
    public class UpgradeCardUI
    {
        public Button cardButton;
        public Image weaponIconImage;
        public TextMeshProUGUI descriptionText;
    }

    [System.Serializable]
    public class UpgradeIconEntry
    {
        public UpgradeType type;
        public Sprite icon;
    }

    [Header("3 Slot Kartu di Upgrade Panel")]
    public UpgradeCardUI[] cards = new UpgradeCardUI[3];

    [Header("Daftar Ikon untuk 7 Kategori Upgrade")]
    public List<UpgradeIconEntry> iconList = new List<UpgradeIconEntry>();

    void OnEnable()
    {
        Time.timeScale = 0f;
        ShowRandomUpgrades();
    }

    public void ShowRandomUpgrades()
    {
        if (UpgradeManager.Instance == null) return;

        // 1. Kumpulkan semua upgrade yang belum mencapai Level 5
        List<UpgradeType> availablePool = new List<UpgradeType>();
        foreach (UpgradeType type in System.Enum.GetValues(typeof(UpgradeType)))
        {
            if (!UpgradeManager.Instance.IsMaxLevel(type))
            {
                availablePool.Add(type);
            }
        }

        // Jika semua 7 kategori sudah Max Lv 5, langsung tutup panel
        if (availablePool.Count == 0)
        {
            ClosePanel();
            return;
        }

        // 2. Acak urutan pool (Fisher-Yates Shuffle)
        for (int i = availablePool.Count - 1; i > 0; i--)
        {
            int randIndex = Random.Range(0, i + 1);
            UpgradeType temp = availablePool[i];
            availablePool[i] = availablePool[randIndex];
            availablePool[randIndex] = temp;
        }

        // 3. Tampilkan maksimal 3 kartu acak yang berbeda
        for (int i = 0; i < cards.Length; i++)
        {
            if (i < availablePool.Count)
            {
                UpgradeType chosenType = availablePool[i];
                cards[i].cardButton.gameObject.SetActive(true);

                if (cards[i].weaponIconImage != null)
                {
                    cards[i].weaponIconImage.sprite = GetIconFor(chosenType);
                    cards[i].weaponIconImage.preserveAspect = true;
                }

                if (cards[i].descriptionText != null)
                {
                    cards[i].descriptionText.text = UpgradeManager.Instance.GetNextLevelDescription(chosenType);
                }

                cards[i].cardButton.onClick.RemoveAllListeners();
                cards[i].cardButton.onClick.AddListener(() =>
                {
                    UpgradeManager.Instance.ApplyUpgrade(chosenType);
                    ClosePanel();
                });
            }
            else
            {
                // Sembunyikan slot kartu berlebih jika sisa upgrade < 3
                cards[i].cardButton.gameObject.SetActive(false);
            }
        }
    }

    private Sprite GetIconFor(UpgradeType type)
    {
        foreach (var entry in iconList)
        {
            if (entry.type == type) return entry.icon;
        }
        return null;
    }

    public void ClosePanel()
    {
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}