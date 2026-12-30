using UnityEngine;

[ExecuteAlways]
public sealed class CreatorBoardLayout : MonoBehaviour
{

    // We separate the board in different parts. The upper part has buttons middle has the grid and botton has de elements
    private const float boardTop = 0.92f;
    private const float panelGap = 0.015f;  //Gap between grid and our elements

    private static string[] Categories = { "PERSONAJES", "BLOQUES", "ENEMIGOS", "EXTRAS" };  // Names of our objects

    private void LateUpdate()
    {
        Apply();
    }

    public void Apply()  // How we distribute our space
    {
        RectTransform canvas = transform.parent as RectTransform;

        if (canvas == null || canvas.rect.height <= 0)
        {
            return;
        }

        // Each cell must have the same width and height
        float cellSize = canvas.rect.width / CreatorBoard.Columns;  // In creator board we have the number of columns and rows we must have
        float boardHeight = cellSize * CreatorBoard.Rows;
        float boardBottom = boardTop - boardHeight / canvas.rect.height;

        ResizeBoard(boardBottom);
        PositionPanels(canvas, boardBottom);
    }

    private void ResizeBoard(float bottom)
    {
        RectTransform frame = (RectTransform)transform;
        //We tranform the upperRiht corner and the lower left corner into vectors
        Vector2 lowerLeft = new Vector2(0, bottom);
        Vector2 upperRight = new Vector2(1, boardTop);

        // If the size changes we change the layout
        if (frame.anchorMin != lowerLeft)
        {
            frame.anchorMin = lowerLeft;
        }
        if (frame.anchorMax != upperRight)
        {
            frame.anchorMax = upperRight;
        }
        
    }

    private void PositionPanels(RectTransform canvas, float boardBottom)
    {
        float panelTop = boardBottom - panelGap;

        foreach (string category in Categories)  // Foreach category in our elements we create a panel
        {
            RectTransform panel = canvas.Find(category) as RectTransform; // We look for the panel in canvas

            if (panel == null)
            {
                continue;
            }

            Vector2 upperRight = new Vector2(panel.anchorMax.x, panelTop);

            if (panel.anchorMax != upperRight)
            {
                panel.anchorMax = upperRight;
            }
        }
    }
}

