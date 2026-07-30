using UnityEngine;
using UnityEngine.EventSystems;

public class MainMenuCarLightHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private Light[] components;

    private void Awake()
    {
        SetLights(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetLights(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SetLights(false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetLights(false);
    }

    public void OnSelect(BaseEventData eventData)
    {
        SetLights(true);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        SetLights(false);
    }

    private void SetLights(bool enabled)
    {
        foreach (Light light in components)
            light.enabled = enabled;
    }
}
