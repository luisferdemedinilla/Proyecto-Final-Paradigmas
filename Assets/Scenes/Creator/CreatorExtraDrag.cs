using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CreatorExtraDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Piece Piece { get; set; }
    private RawImage preview;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        eventData.eligibleForClick = false;
        Canvas canvas = GetComponentInParent<Canvas>().rootCanvas;
        GameObject icon = new GameObject("DraggedExtra", typeof(RectTransform), typeof(RawImage));
        icon.transform.SetParent(canvas.transform, false);
        preview = icon.GetComponent<RawImage>();
        preview.texture = Piece.image;
        preview.raycastTarget = false;
        preview.rectTransform.sizeDelta = new Vector2(56, 56);
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (preview != null)
        {
            preview.transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        OnDisable();
    }

    private void OnDisable()
    {
        if (preview != null)
        {
            Destroy(preview.gameObject);
            preview = null;
        }
    }
}
