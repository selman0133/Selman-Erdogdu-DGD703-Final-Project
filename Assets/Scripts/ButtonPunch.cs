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
        if (breathe != null)
        {
            breathe.Stop();
        }

        transform.DOKill();
        transform.localScale = baseScale;

        transform.DOPunchScale(Vector3.one * punchStrength, duration, 8, 0.8f)
            .OnComplete(() =>
            {
                transform.localScale = baseScale;
                if (breathe != null)
                {
                    breathe.Play();
                }
            });
    }
}