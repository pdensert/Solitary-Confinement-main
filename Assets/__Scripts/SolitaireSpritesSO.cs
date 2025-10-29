// File: SolitaireSpritesSO.cs
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SolitaireSprites", menuName = "ScriptableObjects/SolitaireSpritesSO")]
public class SolitaireSpritesSO : ScriptableObject
{
    [Header("Card Stock")]
    public Sprite cardBack;
    public Sprite cardBackAlt;
    public Sprite cardFront;
    public Sprite cardFrontAlt;

    [Header("Suits")]
    public Sprite suitClub;
    public Sprite suitDiamond;
    public Sprite suitHeart;
    public Sprite suitSpade;

    [Header("Pip Sprites")]
    public Sprite[] faceSprites;  
    public Sprite[] rankSprites;  

    private static SolitaireSpritesSO S;

    public static Dictionary<char, Sprite> SUITS { get; private set; }

    public void Init()
    {
        INIT_STATICS(this);
    }

    static void INIT_STATICS(SolitaireSpritesSO so)
    {
        if (S != null)
        {
            Debug.LogError("SolitaireSpritesSO.S can't be set a 2nd time!");
            return;
        }
        S = so;
        SUITS = new Dictionary<char, Sprite>()
        {
            {'C', S.suitClub},
            {'D', S.suitDiamond},
            {'H', S.suitHeart},
            {'S', S.suitSpade}
        };
    }

    public static Sprite[] RANKS => S.rankSprites;

    public static Sprite GET_FACE(string name)
    {
        foreach (var spr in S.faceSprites)
            if (spr.name == name) return spr;
        return null;
    }

    public static Sprite FRONT
    {
        get { return S.cardFront; }
    }

    public static Sprite BACK => S.cardBack;

    public static void RESET() { S = null; }
}
