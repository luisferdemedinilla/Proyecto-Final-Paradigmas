using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CreatorCell : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IDropHandler
{
    public CreatorScreen screen;
    public int x;  //columns
    public int y; //rows
    public RawImage icon;
    public Image background;  //so we can hace chapes and the background at the same time
    public TextMeshProUGUI badge;

    public void OnDrop(PointerEventData evento)  // Allows us to drop a coin or power
    {
        if (evento.button == PointerEventData.InputButton.Left && evento.pointerDrag != null)
        {
            CreatorExtraDrag extra = evento.pointerDrag.GetComponent<CreatorExtraDrag>();  
            if (extra != null)  // We check is the object is an extra
            {
                screen.DropExtra(extra.Piece, x, y);
            }
        }
    }

    public void OnPointerDown(PointerEventData evento)  //it sees if we press the mouse
    {
        if (evento.button == PointerEventData.InputButton.Left) //if we click left then we add the block
        {
            screen.Paint(x, y, false);
         }
         else if (evento.button == PointerEventData.InputButton.Right)   //if we click rigth we eliminate whatever there was on that position
        {
            screen.Paint(x, y, true);
        }
    }

    public void OnPointerEnter(PointerEventData evento)  //if we keep pressed it keeps painting or eliminating until released
    {
        if (evento.pointerDrag != null && evento.pointerDrag.GetComponent<CreatorExtraDrag>() != null)  // This doesn't apply if we carry an extra
        {
            return;
        }

        Mouse mouse = Mouse.current;

        if (mouse == null)  //we check for existing mouse
        {
            return;
        }

        if (mouse.rightButton.isPressed)  //we continue to paint
        {
            screen.Paint(x, y, true);
        }
        else if (mouse.leftButton.isPressed)
        {
            screen.Paint(x, y, false);
        }
    }
}

