using UnityEngine;
using UnityEngine.EventSystems;

// Tombol membesar sedikit saat disorot mouse atau dipilih lewat keyboard.
public class ButtonHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float speed = 14f;

    private bool isHovered;
    private bool isSelected;

    void Update()
    {
        float target = isHovered || isSelected ? hoverScale : 1f;
        float step = 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * target, step);
    }

    void OnDisable()
    {
        isHovered = false;
        isSelected = false;
        transform.localScale = Vector3.one;
    }

    public void OnPointerEnter(PointerEventData eventData) { isHovered = true; }
    public void OnPointerExit(PointerEventData eventData) { isHovered = false; }
    public void OnSelect(BaseEventData eventData) { isSelected = true; }
    public void OnDeselect(BaseEventData eventData) { isSelected = false; }
}
