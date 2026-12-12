using UnityEngine;
using UnityEngine.EventSystems;

// Masanın üstündeki görünmez dokunma alanı (GameManager çalışırken kendisi oluşturur).
// Parmağın / farenin hareketini değnek için GameManager'a iletir.
public class WandInput : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private GameManager manager;
    private int activePointer = int.MinValue;

    public void Setup(GameManager owner)
    {
        manager = owner;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Aynı anda sadece tek parmak değneği kullanır.
        if (manager == null || activePointer != int.MinValue || !manager.CanDrag) return;

        activePointer = eventData.pointerId;
        manager.WandDown(eventData.position, eventData.pressEventCamera);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointer) return;
        manager.WandMove(eventData.position, eventData.pressEventCamera);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointer) return;

        activePointer = int.MinValue;
        manager.WandUp(eventData.position);
    }
}