using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectionCarousel : MonoBehaviour
{
    [SerializeField] private ScrollRect scroll; 
    
    private float scrollSpeed = 1500f; 
    
    private RectTransform viewport; 
    private RectTransform content;

    private RectTransform lastSelected;

    private float targetX;

    private void Awake() 
    { 
        viewport = scroll.viewport; 
        content = scroll.content;

        targetX = content.anchoredPosition.x;
    }

    private void LateUpdate() 
    { 
        GameObject selected = EventSystem.current.currentSelectedGameObject; 
        
        if (selected == null) return;
        
        RectTransform selectedRect = selected.GetComponent<RectTransform>();
        
        if (selectedRect == null) return;

        if (!selectedRect.IsChildOf(content)) return;

        if (selectedRect != lastSelected)
        {
            lastSelected = selectedRect;
            CalculateTarget(selectedRect);
        }

        Vector2 pos = content.anchoredPosition;

        pos.x = Mathf.MoveTowards(pos.x, targetX, Time.unscaledDeltaTime * scrollSpeed);

        content.anchoredPosition = pos;
    }

    private void CalculateTarget(RectTransform selected)
    {
        Canvas.ForceUpdateCanvases();

        Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, selected);

        float selectedCenter = bounds.center.x;
        float viewportCenter = viewport.rect.center.x;

        float difference = viewportCenter - selectedCenter;

        targetX = content.anchoredPosition.x + difference;

        float maxScroll = Mathf.Max(0f, content.rect.width - viewport.rect.width);

        targetX = Mathf.Clamp(targetX, -maxScroll, 0f);
    }
}
