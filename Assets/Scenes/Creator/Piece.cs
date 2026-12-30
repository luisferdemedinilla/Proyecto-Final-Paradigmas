using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class Piece
{
    // Information of each kind of piece
    public string id, label;
    public Category category;  //Which category the piece belongs to
    public bool isGoal;   // if it ends the game
    [UnityEngine.Serialization.FormerlySerializedAs("prefab")]
    public GameObject gameObject;
    [UnityEngine.Serialization.FormerlySerializedAs("thumbnail")]
    public Texture2D image;
    public bool is_containable; //if it can be contained inside the ? block
    public QuestionBlockContent contentType;

    public bool IsQuestionBlock()
    {
        return category == Category.Blocks && gameObject != null && gameObject.GetComponent<QuestionBlock>() != null;
    }
}
