using UnityEngine;
using UnityEngine.EventSystems;

public class SpriteHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private SpriteOutline outline;
    private bool isSelected;
    private static bool disableHover = false;

    private void Start()
    {
        outline = GetComponent<SpriteOutline>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isSelected && !disableHover)
        {
            if (outline != null)
            {
                outline.EnableOutline();
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isSelected)
        {
            if (outline != null)
            {
                outline.DisableOutline();
            }
        }
    }

    public void SetSelected(bool value)
    {
        isSelected = value;
        if (isSelected)
        {
            if (outline != null)
            {
                outline.EnableOutline();
            }
        }
        else
        {
            if (outline != null)
            {
                outline.DisableOutline();
            }
        }
    }

    public static void SetHoverEnabled(bool enabled)
    {
        disableHover = !enabled;
    }
}
