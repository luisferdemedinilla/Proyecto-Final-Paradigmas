using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class CreatorArrow : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect area = rectTransform.rect;
        float height = Mathf.Min(area.height, area.width / 2.5f);
        float width = height * 2.5f;
        float left = area.center.x - width / 2;
        float shoulder = left + width * .7f;
        float middle = area.center.y;
        float halfStem = height * .23f;

        mesh.AddVert(new Vector3(left, middle - halfStem), color, Vector2.zero);
        mesh.AddVert(new Vector3(left, middle + halfStem), color, Vector2.zero);
        mesh.AddVert(new Vector3(shoulder, middle + halfStem), color, Vector2.zero);
        mesh.AddVert(new Vector3(shoulder, middle - halfStem), color, Vector2.zero);
        mesh.AddTriangle(0, 1, 2);
        mesh.AddTriangle(0, 2, 3);

        mesh.AddVert(new Vector3(shoulder, middle - height / 2), color, Vector2.zero);
        mesh.AddVert(new Vector3(shoulder, middle + height / 2), color, Vector2.zero);
        mesh.AddVert(new Vector3(left + width, middle), color, Vector2.zero);
        mesh.AddTriangle(4, 5, 6);
    }
}
