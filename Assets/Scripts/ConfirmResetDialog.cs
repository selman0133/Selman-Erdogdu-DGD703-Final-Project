using UnityEngine;

// Settings panelindeki "Reset Progress" onay penceresi.
// ConfirmPanel objesine eklenir (PopupPanel ile aynı objede olmalı).
public class ConfirmResetDialog : MonoBehaviour
{
    [SerializeField] private PopupPanel dialog;
    [SerializeField] private SettingsPanel settingsPanel; // Yes'e basınca Settings de kapanır

    private void Awake()
    {
        if (dialog == null) dialog = GetComponent<PopupPanel>();
        if (settingsPanel == null) settingsPanel = GetComponentInParent<SettingsPanel>();
    }

    // Reset Progress butonunun On Click'ine bağlanır.
    public void Show()
    {
        ConfirmDialogStyler.Apply(dialog, No, Yes);
        dialog.Open();
    }

    // No: hiçbir şey değişmez, sadece onay penceresi kapanır.
    public void No()
    {
        dialog.Close();
    }

    // Yes: Level 1 ve 0 coin, onay penceresi ve Settings kapanır, ana menü görünür.
    public void Yes()
    {
        GameData.ResetProgress();
        dialog.Close();
        if (settingsPanel != null) settingsPanel.Close();
    }
}