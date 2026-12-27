using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectClickHandler : MonoBehaviour, IPointerDownHandler
{
    public ScriptableObject objectData;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (objectData is ICelestialObject celestialObject)
        {
            UIManager.Instance.OpenScanPanel(gameObject, celestialObject);
        }
    }
}
