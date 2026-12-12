using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SettingsToggle : MonoBehaviour
{
    [SerializeField] private SettingType setting;
    [SerializeField] private Image icon;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Sprite offSprite;

    private void Awake()
    {
        if (icon == null)
        {
            icon = GetComponent<Image>();
        }

        GetComponent<Button>().onClick.AddListener(Toggle);
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Toggle()
    {
        GameSettings.Set(setting, !GameSettings.Get(setting));
        Refresh();
    }

    private void Refresh()
    {
        icon.sprite = GameSettings.Get(setting) ? onSprite : offSprite;
    }
}