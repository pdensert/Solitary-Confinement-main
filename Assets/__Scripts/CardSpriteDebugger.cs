using UnityEngine;

public class CardSpriteDebugger : MonoBehaviour
{
    // You can attach this to your Game object that has SolitaireDeck
    public SolitaireDeck deck;

    void Start()
    {
        if (deck == null)
        {
            deck = FindObjectOfType<SolitaireDeck>();
        }

        if (deck == null)
        {
            Debug.LogError("❌ No SolitaireDeck found in scene!");
            return;
        }

        var s = deck.sprites;
        if (s == null)
        {
            Debug.LogError("❌ SolitaireDeck.sprites is NOT assigned!");
            return;
        }

        Debug.Log("✅ Found SolitaireSpritesSO: " + s.name);

        // Check basic assets
        Debug.Log($"Front: {(s.cardFront ? s.cardFront.name : "❌ MISSING")}");
        Debug.Log($"Back: {(s.cardBack ? s.cardBack.name : "❌ MISSING")}");
        Debug.Log($"Suit Clubs: {(s.suitClub ? s.suitClub.name : "❌ MISSING")}");
        Debug.Log($"Suit Diamonds: {(s.suitDiamond ? s.suitDiamond.name : "❌ MISSING")}");
        Debug.Log($"Suit Hearts: {(s.suitHeart ? s.suitHeart.name : "❌ MISSING")}");
        Debug.Log($"Suit Spades: {(s.suitSpade ? s.suitSpade.name : "❌ MISSING")}");

        // Check rank array
        if (s.rankSprites == null)
        {
            Debug.LogError("❌ rankSprites array is null!");
        }
        else
        {
            Debug.Log($"RankSprites length = {s.rankSprites.Length}");
            for (int i = 0; i < s.rankSprites.Length; i++)
            {
                string name = s.rankSprites[i] ? s.rankSprites[i].name : "❌ MISSING";
                Debug.Log($"   Index {i}: {name}");
            }
        }

        // Check face sprites
        if (s.faceSprites == null || s.faceSprites.Length == 0)
        {
            Debug.Log("ℹ️ No faceSprites assigned (that’s okay).");
        }
        else
        {
            Debug.Log($"Found {s.faceSprites.Length} face sprites.");
        }

        // Prefabs
        Debug.Log($"prefabCard: {(deck.prefabCard ? deck.prefabCard.name : "❌ MISSING")}");
        Debug.Log($"prefabSprite: {(deck.prefabSprite ? deck.prefabSprite.name : "❌ MISSING")}");
    }
}