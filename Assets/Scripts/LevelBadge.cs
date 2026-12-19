using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Game ekranında can kutusunun hemen üstüne tek satır "Level 3" yazısı ekler (kodla, sahneye dokunmadan).
public static class LevelBadge
{
    public static void Build(RectTransform[] anchorRects, int level)
    {
        if (anchorRects == null || anchorRects.Length == 0 || anchorRects[0] == null) return;
        Transform parent = anchorRects[0].parent;
        if (parent == null || parent.Find("LevelBadge") != null) return;

        Canvas.ForceUpdateCanvases();

        // Can kutusu (arka plan hapı) varsa onun üstüne, yoksa canların üstüne konumlandır.
        RectTransform box = parent as RectTransform;
        Vector3[] corners = new Vector3[4];
        float topY = float.MinValue;
        Vector3 center = Vector3.zero;
        if (box != null && box.rect.height < 250f)
        {
            box.GetWorldCorners(corners);
            topY = corners[1].y;
            center = (corners[0] + corners[2]) * 0.5f;
        }
        else
        {
            int count = 0;
            foreach (RectTransform r in anchorRects)
            {
                if (r == null) continue;
                r.GetWorldCorners(corners);
                topY = Mathf.Max(topY, corners[1].y);
                center += (corners[0] + corners[2]) * 0.5f;
                count++;
            }
            center /= Mathf.Max(1, count);
        }
        Vector3 top = center;
        top.y = topY;

        RectTransform badge = UIKit.MakeRect("LevelBadge", parent, Vector2.zero, new Vector2(500f, 100f));
        badge.anchorMin = badge.anchorMax = new Vector2(0.5f, 0.5f);
        badge.pivot = new Vector2(0.5f, 0f);
        Vector3 local = parent.InverseTransformPoint(top);
        badge.anchoredPosition = new Vector2(local.x, local.y + 6f);

        LayoutElement ignore = badge.gameObject.AddComponent<LayoutElement>();
        ignore.ignoreLayout = true;

        TMP_Text label = UIKit.MakeText("LevelText", badge, Vector2.zero, new Vector2(500f, 100f), "Level " + level, 76f, Color.white);
        label.outlineWidth = 0f;

        badge.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
        badge.gameObject.AddComponent<LevelBadgeVisibility>();
        badge.SetAsLastSibling();
    }
}

// Pencere (Pause, Win, Lose, Settings) veya tutorial açıkken Level yazısını gizler.
public class LevelBadgeVisibility : MonoBehaviour
{
    private CanvasGroup group;
    private PopupPanel[] panels;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        panels = Object.FindObjectsByType<PopupPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    private void Update()
    {
        bool popupOpen = TutorialPanel.Open;
        for (int i = 0; i < panels.Length && !popupOpen; i++)
        {
            if (panels[i] != null && panels[i].IsOpen) popupOpen = true;
        }
        group.alpha = popupOpen ? 0f : 1f;
    }
}
