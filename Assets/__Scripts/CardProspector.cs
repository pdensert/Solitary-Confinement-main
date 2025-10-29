// File: CardProspector.cs

using UnityEngine;

[DisallowMultipleComponent]
public class CardProspector : SolitaireCard
{
    [Header("Migration")]
    [TextArea]
    public string legacyNote =
        "This adapter maps old CardProspector to SolitaireCard. " +
        "Prospector-specific state (eCardState, layout slots, hiddenBy, etc.) " +
        "has been removed. Input now flows through SolitaireCard drag logic. " +
        "A simple click will attempt an auto-move to the foundation.";

    
    void OnMouseUpAsButton()
    {
        if (!faceUp) return;
        if (SolitaireGame.Instance != null)
        {
            SolitaireGame.Instance.TryAutoMoveToFoundation(this);
        }
    }
}
