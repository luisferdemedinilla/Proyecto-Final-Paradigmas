using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CreatorCell : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler
{
    public CreatorScreen screen;
    public int x;  //columns
    public int y; //rows
    public RawImage icon;
    public Image background;  //so we can hace chapes and the background at the same time
    public TextMeshProUGUI badge;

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

