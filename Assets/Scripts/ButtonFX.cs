using UnityEngine;
using UnityEngine.UI;

// Sahnedeki tüm butonlara (kapalı olanlar dahil) üzerine gelince kararma efekti ekler.
public static class ButtonFX
{
    public static void InstallAll()
    {
        Button[] buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i].GetComponent<HoverDarken>() != null) continue;

            // Koddan yapılan butonlar (PressScale'li) zaten Unity geçişiyle kararır; sadece ikonlu olanlara ekle.
            bool codeMade = buttons[i].GetComponent<PressScale>() != null;
            bool hasChildImages = buttons[i].GetComponentsInChildren<Image>(true).Length > 1;
            if (!codeMade || hasChildImages)
            {
                buttons[i].gameObject.AddComponent<HoverDarken>();
            }
        }
    }
}

