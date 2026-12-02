
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DragClothesScript : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image targetSlot;
    public RectTransform characterArea;

    private Canvas canvas;
    private GameObject dragCopy;
    private Image sourceImage;

    void Awake()
    {
        canvas = GetComponentInParent<Canvas>().rootCanvas;
        sourceImage = GetComponent<Image>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        dragCopy = new GameObject("DragCopy",
            typeof(RectTransform), typeof(Image));

        dragCopy.transform.SetParent(canvas.transform, false);
        dragCopy.transform.SetAsLastSibling();

        Image copyImage = dragCopy.GetComponent<Image>();
        copyImage.sprite = sourceImage.sprite;
        copyImage.preserveAspect = true;
        copyImage.raycastTarget = false;

        RectTransform rect = dragCopy.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(180, 180);

        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragCopy == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.GetComponent<RectTransform>(),
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 position);

        dragCopy.GetComponent<RectTransform>().anchoredPosition = position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (targetSlot != null && characterArea != null
            && characterArea.gameObject.activeInHierarchy
            && RectTransformUtility.RectangleContainsScreenPoint(
                characterArea,
                eventData.position,
                eventData.pressEventCamera))
        {
            targetSlot.sprite = sourceImage.sprite;
            targetSlot.preserveAspect = true;
            targetSlot.enabled = true;
        }

        Destroy(dragCopy);
    }
}
