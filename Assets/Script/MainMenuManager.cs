using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panel UI")]
    public GameObject selectionStagePanel;  // Tarik objek "Selection Stage" ke sini
    public GameObject settingPanel;         // Tarik panel Setting ke sini (jika sudah ada)
    public GameObject collectionPanel;      // Opsional: tarik panel Collection jika ada

    [Header("Nama Scene Gameplay")]
    public string gameplaySceneName = "SampleScene";

    [Header("Pengaturan Audio (Opsional di Panel Setting)")]
    public Slider volumeSlider;

    void Start()
    {
        // Pastikan waktu berjalan normal saat kembali dari Gameplay ke Main Menu
        Time.timeScale = 1f;

        // Pastikan sub-panel tertutup di awal
        if (selectionStagePanel != null) selectionStagePanel.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(false);
        if (collectionPanel != null) collectionPanel.SetActive(false);

        // Muat pengaturan volume tersimpan jika ada Slider
        if (volumeSlider != null)
        {
            float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
            volumeSlider.value = savedVolume;
            AudioListener.volume = savedVolume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    // =========================================================
    // TOMBOL UTAMA (PLAY, SETTING, COLLECTION, EXIT)
    // =========================================================

    // Dipasang pada tombol "Play" -> membuka panel Selection Stage
    public void OnClickPlay()
    {
        CloseAllSubPanels();
        if (selectionStagePanel != null)
        {
            selectionStagePanel.SetActive(true);
        }
    }

    // Dipasang pada tombol "Setting" -> membuka panel Setting
    public void OnClickSetting()
    {
        CloseAllSubPanels();
        if (settingPanel != null)
        {
            settingPanel.SetActive(true);
        }
    }

    // Dipasang pada tombol "Collection" (Opsional)
    public void OnClickCollection()
    {
        CloseAllSubPanels();
        if (collectionPanel != null)
        {
            collectionPanel.SetActive(true);
        }
    }

    // Dipasang pada tombol Back / Close di dalam panel Selection Stage atau Setting
    public void CloseAllSubPanels()
    {
        if (selectionStagePanel != null) selectionStagePanel.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(false);
        if (collectionPanel != null) collectionPanel.SetActive(false);
    }

    // Dipasang pada tombol "Exit" / "Quit"
    public void OnClickExit()
    {
        Debug.Log("Keluar dari game...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // =========================================================
    // PILIH STAGE -> MASUK KE GAMEPLAY
    // =========================================================

    // Dipasang pada kartu Stage utama (misal Forest / Normal)
    public void PlayDefaultStage()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplaySceneName);
    }

    // Dipasang pada tombol Stage tertentu dengan mengetik nama Scene di Inspector
    public void LoadStageByName(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    // =========================================================
    // FUNGSI SETTING (VOLUME & FULLSCREEN)
    // =========================================================

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }
}