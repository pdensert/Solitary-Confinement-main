// File: SolitaireDeck.cs
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SolitaireJsonDeck))]
public class SolitaireDeck : MonoBehaviour
{
    [Header("Inscribed")]
    public SolitaireSpritesSO sprites;
    public GameObject prefabCard;
    public GameObject prefabSprite;
    public bool startFaceUp = true;

    [Header("Dynamic")]
    public Transform deckAnchor;
    public List<SolitaireCard> cards;

    private SolitaireJsonDeck jsonDeck;

    public static GameObject SPRITE_PREFAB { get; private set; }

    public void InitDeck()
    {
        SPRITE_PREFAB = prefabSprite;

        sprites.Init();
        jsonDeck = GetComponent<SolitaireJsonDeck>();

        if (GameObject.Find("_Deck") == null)
        {
            var anchorGO = new GameObject("_Deck");
            deckAnchor = anchorGO.transform;
        }
        MakeCards();
    }

    void MakeCards()
    {
        cards = new List<SolitaireCard>();
        string suits = "CDHS";
        for (int i = 0; i < 4; i++)
        {
            for (int j = 1; j <= 13; j++)
            {
                var c = MakeCard(suits[i], j);
                cards.Add(c);
            }
        }
    }

    SolitaireCard MakeCard(char suit, int rank)
    {
        GameObject go = Instantiate(prefabCard, deckAnchor);
        var card = go.GetComponent<SolitaireCard>();
        card.Init(suit, rank, startFaceUp);
        return card;
    }

    public static void Shuffle(ref List<SolitaireCard> refCards)
    {
        List<SolitaireCard> tCards = new List<SolitaireCard>();
        while (refCards.Count > 0)
        {
            int ndx = Random.Range(0, refCards.Count);
            tCards.Add(refCards[ndx]);
            refCards.RemoveAt(ndx);
        }
        refCards = tCards;
    }
}
