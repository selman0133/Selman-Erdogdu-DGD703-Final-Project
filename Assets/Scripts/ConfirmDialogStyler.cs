using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

// "Reset Progress" onay penceresini mobil oyunlardaki gibi kartlı, uyarı rozetli bir diyaloğa çevirir.
public static class ConfirmDialogStyler
{
    public static void Apply(PopupPanel dialog, UnityAction onCancel, UnityAction onConfirm)
    {
        if (dialog == null) return;

        Transform window = dialog.transform.Find("Window");
        if (window == null || window.Find("ConfirmCard") != null) return;

        // Arka plan karartması: result ekranlarıyla aynı lacivert ton
        Image dim = dialog.GetComponent<Image>();
        if (dim != null) dim.color = new Color(0.03f, 0.08f, 0.2f, 0.88f);

        // Eski basit görünümü gizle (eski Yes/No butonları dahil)
        Graphic[] old = window.GetComponentsInChildren<Graphic>(true);
        for (int i = 0; i < old.Length; i++) old[i].enabled = false;

        Transform yes = window.Find("YesButton");
        Transform no = window.Find("NoButton");
        if (yes != null) yes.gameObject.SetActive(false);
        if (no != null) no.gameObject.SetActive(false);

        Sprite panel = ResultPanelStyler.BigPanel;

        Image border = UIKit.MakeImage("ConfirmCard", window, new Vector2(0f, 0f), new Vector2(800f, 640f), panel, Color.white, true);
        UIKit.MakeImage("CardBody", window, new Vector2(0f, 0f), new Vector2(770f, 610f), panel, new Color(0.1f, 0.3f, 0.58f, 1f), true);
        UIKit.MakeImage("CardInner", window, new Vector2(0f, 0f), new Vector2(730f, 570f), panel, new Color(0.14f, 0.4f, 0.74f, 1f), true);

        // Uyarı rozeti (kartın üst kenarında)
        UIKit.MakeImage("BadgeRing", window, new Vector2(0f, 320f), new Vector2(180f, 180f), ShapeSprites.Circle, Color.white, false);
        Image badge = UIKit.MakeImage("Badge", window, new Vector2(0f, 320f), new Vector2(156f, 156f), ShapeSprites.Circle, new Color(0.92f, 0.25f, 0.22f, 1f), false);
        UIKit.AddOutline(badge.gameObject, UIKit.Navy, 3f);
        TMP_Text mark = UIKit.MakeText("Mark", window, new Vector2(0f, 322f), new Vector2(156f, 156f), "!", 110f, Color.white);
        UIKit.Outlined(mark);

        TMP_Text title = UIKit.MakeText("Title", window, new Vector2(0f, 150f), new Vector2(700f, 100f), "Reset Progress?", 70f, Color.white);
        UIKit.Outlined(title);

        TMP_Text message = UIKit.MakeText("Message", window, new Vector2(0f, 20f), new Vector2(680f, 150f),
            "All your coins, levels and\nskins will be lost.", 44f, new Color(0.92f, 0.97f, 1f, 1f));
        message.fontStyle = FontStyles.Bold;

        Button cancel = UIKit.MakeButton("CancelButton", window, new Vector2(-170f, -190f), new Vector2(320f, 120f), new Color(0.3f, 0.72f, 0.98f, 1f), "Cancel", 54f);
        cancel.onClick.AddListener(onCancel);

        Button reset = UIKit.MakeButton("ResetButton", window, new Vector2(170f, -190f), new Vector2(320f, 120f), new Color(0.92f, 0.28f, 0.24f, 1f), "Reset", 54f);
        reset.onClick.AddListener(onConfirm);
        UIKit.Breathe(reset);
    }
}

