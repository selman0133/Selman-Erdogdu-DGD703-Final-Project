using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("UI Referansları")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private TextMeshProUGUI statusText;

    private void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (statusText != null)
            statusText.text = "";
    }

    public void OnPlayButtonClicked()
    {
        Debug.Log("PLAY butonuna basıldı!");
        ShowFeedback("PLAY butonuna basıldı!");

        // Eğer Build Settings'te bir sonraki sahne eklendiyse yükler:
        // SceneManager.LoadScene("GameScene");
    }

    public void OnSettingsButtonClicked()
    {
        Debug.Log("SETTINGS butonuna basıldı!");
        ShowFeedback("SETTINGS açıldı!");

        if (settingsPanel != null)
            settingsPanel.SetActive(!settingsPanel.activeSelf);
    }

    public void OnQuitButtonClicked()
    {
        Debug.Log("QUIT butonuna basıldı!");
        ShowFeedback("QUIT butonuna basıldı!");

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void ShowFeedback(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}