using System.Collections.Generic;
using UnityEngine;

public class CreatorExtras : ScriptableObject
{
    [SerializeField] private GameObject questionBlock;
    [SerializeField] private Piece[] items;

    public static void Configure(List<Piece> pieces)
    {
        CreatorExtras catalog = Resources.Load<CreatorExtras>("CreatorExtras");

        // Use the playable prefab for the question block
        foreach (Piece piece in pieces)
        {
            if (piece.label == "Bloque ?")
            {
                piece.gameObject = catalog.questionBlock;
                break;
            }
        }

        foreach (Piece item in catalog.items)
        {
            bool found = false;
            // Keep enemies before extras so the buttons match the catalog
            for (int i = 0; i < pieces.Count; i++)
            {
                if (item.category == Category.Enemies && pieces[i].category == Category.Extras)
                {
                    pieces.Insert(i, item);
                    found = true;
                    break;
                }

                if (pieces[i].id == item.id)
                {
                    pieces[i] = item;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                pieces.Add(item);
            }
        }
    }

    public static GameObject PrefabFor(Piece piece, QuestionBlockContent content)
    {
        if (piece.IsQuestionBlock())
        {
            if (content == QuestionBlockContent.Mushroom)
            {
                return Resources.Load<GameObject>("CreatorBlockMushroom");
            }

            if (content == QuestionBlockContent.FireFlower)
            {
                return Resources.Load<GameObject>("CreatorBlockFireFlower");
            }

            if (content == QuestionBlockContent.Star)
            {
                return Resources.Load<GameObject>("CreatorBlockStar");
            }
        }

        // The original question block already contains a coin
        return piece.gameObject;
    }
}
