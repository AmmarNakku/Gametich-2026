using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public sealed class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform visual;
    [SerializeField, Min(1f)] private float hoverScale = 1.06f;

    private bool isHovered;
    private Vector3 restScale;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isHovered || visual == null)
            return;

        restScale = visual.localScale;
        visual.localScale = restScale * hoverScale;
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ResetScale();
    }

    private void OnDisable()
    {
        ResetScale();
    }

    private void ResetScale()
    {
        if (!isHovered)
            return;

        if (visual != null)
            visual.localScale = restScale;

        isHovered = false;
    }
}
