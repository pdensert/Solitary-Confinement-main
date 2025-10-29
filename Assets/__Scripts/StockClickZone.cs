using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class StockClickZone : MonoBehaviour
{
    void OnMouseUpAsButton()
    {
        if (SolitaireGame.Instance != null)
            SolitaireGame.Instance.StockClicked();
    }
}
