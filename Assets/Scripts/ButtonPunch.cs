using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private float punchStrength = 0.2f;
    [SerializeField] private float duration = 0.3f;

    private Vector3 baseScale;
    private ButtonBreathe breathe;

    private void Awake()
    {
        baseScale = transform.localScale;
        breathe = GetComponent<ButtonBreathe>();
        GetComponent<Button>().onClick.AddListener(Punch);
    }

    private void Punch()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
        }

        if (GameSettings.VibrationOn)
        {
            Vibrate();
        }

        if (breathe != null)
        {
            breathe.Stop();
        }

        transform.DOKill();
        transform.localScale = baseScale;

        transform.DOPunchScale(Vector3.one * punchStrength, duration, 8, 0.8f)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                transform.localScale = baseScale;
                if (breathe != null)
                {
                    breathe.Play();
                }
            });
    }

    private void Vibrate()
    {
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }
}