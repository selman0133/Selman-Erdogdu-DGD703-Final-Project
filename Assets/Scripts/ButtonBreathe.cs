using UnityEngine;
using DG.Tweening;

public class ButtonBreathe : MonoBehaviour
{
    [SerializeField] private float scaleAmount = 1.06f;
    [SerializeField] private float duration = 1.2f;

    private Vector3 baseScale;
    private Tween tween;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        Play();
    }

    private void OnDisable()
    {
        Stop();
    }

    // Butonu büyütmek için: taban ölçeği çarpar, nefes almaya yeni ölçekten devam eder.
    public void ScaleBase(float factor)
    {
        baseScale *= factor;
        if (isActiveAndEnabled) Play();
        else transform.localScale = baseScale;
    }

    public void Play()
    {
        Stop();
        transform.localScale = baseScale;
        tween = transform.DOScale(baseScale * scaleAmount, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    public void Stop()
    {
        if (tween != null)
        {
            tween.Kill();
            tween = null;
        }

        transform.localScale = baseScale;
    }
}