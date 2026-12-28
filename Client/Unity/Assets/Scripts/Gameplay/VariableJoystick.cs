using UnityEngine;
using UnityEngine.EventSystems;

public class VariableJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform handle;
    [SerializeField] private float radius = 90f;
    private RectTransform baseRect;

    public float Horizontal { get; private set; }
    public float Vertical { get; private set; }

    private void Awake()
    {
        baseRect = transform as RectTransform;
        if (handle == null && transform.childCount > 0) handle = transform.GetChild(0).GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect,eventData.position,eventData.pressEventCamera,out position);
        position = Vector2.ClampMagnitude(position,radius);
        handle.anchoredPosition = position;
        Horizontal = position.x/radius;
        Vertical = position.y/radius;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        handle.anchoredPosition = Vector2.zero;
        Horizontal = 0;
        Vertical = 0;
    }
}
