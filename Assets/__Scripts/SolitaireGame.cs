using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(SolitaireDeck))]
[RequireComponent(typeof(SolitaireLayoutConfig))]
public class SolitaireGame : MonoBehaviour
{
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip shuffleSound;
    [SerializeField] private AudioClip foundationSound;

    private AudioSource audioSource;

    public static SolitaireGame Instance { get; private set; }

    [Header("UI & Theme")]
    public Image progressBarFill;  
    public SpriteRenderer backgroundRenderer;

    [Header("Dynamic")]
    public List<SolitaireCard> stock = new();
    public List<SolitaireCard> waste = new();
    public List<List<SolitaireCard>> tableau = new();     
    public List<List<SolitaireCard>> foundations = new(); 

    SolitaireDeck deck;
    SolitaireLayout layout;
    Transform anchorRoot;
    
    [Header("Backgrounds")]
    public Sprite[] backgrounds;                
    public int currentBackgroundIndex = 0;
    [SerializeField] private Image backgroundImage; 

    void ApplyBackground(int index)
    {
        if (backgroundImage == null)
        {
            Debug.LogError("Background Image not assigned!");
            return;
        }

        if (index < 0 || index >= backgrounds.Length)
        {
            Debug.LogError("Invalid background index: " + index);
            return;
        }

        backgroundImage.sprite = backgrounds[index];
        Debug.Log("Applied background: " + backgrounds[index].name);
    }

    public void NextBackground()
    {
        Debug.Log("NextBackground called");

        if (backgrounds == null)
        {
            Debug.LogWarning("Backgrounds array is null!");
            return;
        }

        if (backgrounds.Length == 0)
        {
            Debug.LogWarning("Backgrounds array is empty!");
            return;
        }

        currentBackgroundIndex = (currentBackgroundIndex + 1) % backgrounds.Length;
        Debug.Log("Switching to background index: " + currentBackgroundIndex);
        ApplyBackground(currentBackgroundIndex);
    }

    void Awake()
    {
        if (Instance != null) { Debug.LogError("SolitaireGame set twice!"); return; }
        Instance = this;
    }

    void Start()
    {
        deck = GetComponent<SolitaireDeck>();
        layout = GetComponent<SolitaireLayoutConfig>().layout;

        deck.InitDeck();
        var all = new List<SolitaireCard>(deck.cards);
        SolitaireDeck.Shuffle(ref all);

        if (anchorRoot == null) anchorRoot = new GameObject("_Layout").transform;

        tableau.Clear(); foundations.Clear();
        for (int i = 0; i < 7; i++) tableau.Add(new List<SolitaireCard>());
        for (int i = 0; i < 4; i++) foundations.Add(new List<SolitaireCard>());

        
        int dealIndex = 0;
        for (int col = 0; col < 7; col++)
        {
            for (int depth = 0; depth <= col; depth++)
            {


                var card = all[dealIndex++];


                card.faceUp = false;

                tableau[col].Add(card);
                PlaceInTableau(card, col, depth);


                if (depth == col)
                    card.faceUp = true;
            }
        }


        while (dealIndex < all.Count) stock.Add(all[dealIndex++]);
        LayoutStockAndWaste();
        UpdateProgressUI();

        currentBackgroundIndex = PlayerPrefs.GetInt("SolitaireBGIndex", 0);
        ApplyBackground(currentBackgroundIndex);

        CreateOrMoveStockZone();
    }

    GameObject stockZone;

    void CreateOrMoveStockZone()
    {
        if (stockZone == null)
        {
            stockZone = new GameObject("StockClickZone");
            stockZone.transform.SetParent(anchorRoot, false);

            var bc = stockZone.AddComponent<BoxCollider2D>();
            bc.isTrigger = false;
            
            bc.size = new Vector2(2.6f, 3.6f);

            stockZone.AddComponent<StockClickZone>();
        }
        stockZone.transform.position = ToWorld(layout.stock);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            SwirlReshuffleAndRedeal();
    }

    
    Vector3 ToWorld(LayoutPoint p, float z = 0) =>
        new Vector3(p.x * layout.multiplier.x, p.y * layout.multiplier.y, z);

    void LayoutStockAndWaste()
    {
        
        for (int i = 0; i < stock.Count; i++)
        {
            var c = stock[i];
            c.transform.SetParent(anchorRoot);

            var pos = ToWorld(layout.stock);
            
            pos.z = -0.1f * i;              
            c.transform.position = pos;

            c.faceUp = false;
            c.SetSpriteSortingLayer(layout.stock.layer);

            c.SetSortingOrder(10 * i);

            CreateOrMoveStockZone();
        }

        for (int i = 0; i < waste.Count; i++)
        {
            var c = waste[i];
            c.transform.SetParent(anchorRoot);

            var pos = ToWorld(layout.waste);
            pos.x += 0.30f * i;           
            pos.z = -0.01f * i;            
            c.transform.position = pos;

            c.faceUp = true;
            c.SetSpriteSortingLayer(layout.waste.layer);
            c.SetSortingOrder(10 * i);
        }
    }


    void PlaceInTableau(SolitaireCard c, int col, int depth)
    {
        c.transform.SetParent(anchorRoot);
        var anchor = layout.tableau[col];

        var pos = ToWorld(anchor, -0.01f * depth);
        pos.y += layout.tableauVerticalOffset * depth;   
        c.transform.position = pos;

        c.SetSpriteSortingLayer(anchor.layer);
        c.SetSortingOrder(depth);
    }


    void PlaceOnFoundation(SolitaireCard c, int fIndex)
    {
        c.transform.SetParent(anchorRoot);
        var anchor = layout.foundations[fIndex];
        var depth = foundations[fIndex].Count;
        var pos = ToWorld(anchor, -0.01f * depth);
        c.transform.position = pos;
        c.SetSpriteSortingLayer(anchor.layer);
        c.SetSortingOrder(depth);
    }


    SolitaireCard TopOrNull(List<SolitaireCard> list) => list.Count > 0 ? list[list.Count - 1] : null;

    int ColumnIndexOf(SolitaireCard c)
    {
        for (int i = 0; i < tableau.Count; i++)
            if (tableau[i].Contains(c)) return i;
        return -1;
    }

    SolitaireCard CardUnderPointerExcept(SolitaireCard ignore)
    {
        var cam = Camera.main;
        var m = Input.mousePosition;
        m.z = -cam.transform.position.z;
        Vector2 pt = cam.ScreenToWorldPoint(m);

        var hits = Physics2D.OverlapPointAll(pt);
        foreach (var h in hits)
        {
            var c = h.GetComponentInParent<SolitaireCard>();
            if (c != null && c != ignore)
                return c;
        }
        return null;
    }

    SolitaireCard CardUnderPointerExceptGroup(HashSet<SolitaireCard> ignore)
    {
        var cam = Camera.main;
        var m = Input.mousePosition;
        m.z = -cam.transform.position.z;
        Vector2 pt = cam.ScreenToWorldPoint(m);

        var hits = Physics2D.OverlapPointAll(pt);
        foreach (var h in hits)
        {
            var c = h.GetComponentInParent<SolitaireCard>();
            if (c != null && !ignore.Contains(c))
                return c;
        }
        return null;
    }

    void MoveCardToTableau(SolitaireCard c, int colTarget)
    {
        int colFrom = ColumnIndexOf(c);
        RemoveFromAllContainers(c);

        var depth = tableau[colTarget].Count;
        tableau[colTarget].Add(c);
        PlaceInTableau(c, colTarget, depth);
        c.faceUp = true;

        if (colFrom >= 0) FlipLastOfEachColumnIfNeeded();
    }

    void MoveCardToFoundation(SolitaireCard c, int fIndex)
    {
        int colFrom = ColumnIndexOf(c);
        RemoveFromAllContainers(c);

        foundations[fIndex].Add(c);

        PlaceOnFoundation(c, fIndex);
        AudioManager.instance.PlaySoundFXClip(foundationSound, transform, 1f);

        c.faceUp = true;

        if (colFrom >= 0) FlipLastOfEachColumnIfNeeded();
        UpdateProgressUI();
    }

    void MoveGroupToTableau(List<SolitaireCard> group, int targetCol)
    {
        foreach (var c in group) RemoveFromAllContainers(c);

        int depth = tableau[targetCol].Count;
        for (int i = 0; i < group.Count; i++)
        {
            var c = group[i];
            tableau[targetCol].Add(c);
            PlaceInTableau(c, targetCol, depth);
            c.faceUp = true;
            depth++;
        }

        FlipLastOfEachColumnIfNeeded();
    }

    public void HandleDrop(SolitaireCard card)
    {
        int nearFoundation = GetNearestFoundationIndex(card.transform.position, 0.9f);
        if (nearFoundation >= 0)
        {
            var topF = TopOrNull(foundations[nearFoundation]);
            if (card.CanPlaceOnFoundation(topF))
            {
                MoveCardToFoundation(card, nearFoundation);
                return;
            }
        }

        var targetCard = CardUnderPointerExcept(card);
        if (targetCard != null)
        {
            int targetCol = ColumnIndexOf(targetCard);
            if (targetCol >= 0)
            {
                var topT = TopOrNull(tableau[targetCol]);
                if (card.CanStackOnTableau(topT))
                {
                    MoveCardToTableau(card, targetCol);
                    return;
                }
            }
        }

        int nearColumn = GetNearestTableauColumn(card.transform.position, 1.6f); 
        if (nearColumn >= 0)
        {
            var topT = TopOrNull(tableau[nearColumn]);
            if (card.CanStackOnTableau(topT))
            {
                MoveCardToTableau(card, nearColumn);
                return;
            }
        }

        SnapBackToOrigin(card);
    }

    public void HandleDropGroup(List<SolitaireCard> group, SolitaireCard lead, Dictionary<SolitaireCard, Vector3> origin)
    {
        if (group == null || group.Count == 0) return;
        var ignore = new HashSet<SolitaireCard>(group);

        if (group.Count == 1)
        {
            int f = GetNearestFoundationIndex(lead.transform.position, 0.9f);
            if (f >= 0)
            {
                var topF = TopOrNull(foundations[f]);
                if (lead.CanPlaceOnFoundation(topF))
                {
                    MoveCardToFoundation(lead, f);
                    return;
                }
            }
        }

        var targetCard = CardUnderPointerExceptGroup(ignore);
        if (targetCard != null)
        {
            int targetCol = ColumnIndexOf(targetCard);
            if (targetCol >= 0)
            {
                var topT = TopOrNull(tableau[targetCol]);
                if (lead.CanStackOnTableau(topT))
                {
                    MoveGroupToTableau(group, targetCol);
                    return;
                }
            }
        }

        int nearCol = GetNearestTableauColumn(lead.transform.position, 1.6f);
        if (nearCol >= 0)
        {
            var topT = TopOrNull(tableau[nearCol]);
            if (lead.CanStackOnTableau(topT))
            {
                MoveGroupToTableau(group, nearCol);
                return;
            }
        }

        SnapBackGroup(group, origin);
    }

    public void TryAutoMoveToFoundation(SolitaireCard card)
    {
        
        int fIndex = SuitToFoundationIndex(card.suit);
        var top = TopOrNull(foundations[fIndex]);
        if (card.CanPlaceOnFoundation(top))
        {
            RemoveFromAllContainers(card);
            foundations[fIndex].Add(card);
            PlaceOnFoundation(card, fIndex);
            card.faceUp = true;
            UpdateProgressUI();
        }
    }

    void SnapBackToOrigin(SolitaireCard c)
    {
        
        for (int col = 0; col < tableau.Count; col++)
        {
            int idx = tableau[col].IndexOf(c);
            if (idx >= 0) { PlaceInTableau(c, col, idx); return; }
        }
        
        int wIdx = waste.IndexOf(c);
        if (wIdx >= 0) { LayoutStockAndWaste(); return; }
        
        int sIdx = stock.IndexOf(c);
        if (sIdx >= 0) { LayoutStockAndWaste(); return; }
        
        for (int i = 0; i < foundations.Count; i++)
        {
            int fIdx = foundations[i].IndexOf(c);
            if (fIdx >= 0) { PlaceOnFoundation(c, i); return; }
        }
    }

    void SnapBackGroup(List<SolitaireCard> group, Dictionary<SolitaireCard, Vector3> origin)
    {
        foreach (var c in group)
        {
            if (origin != null && origin.TryGetValue(c, out var pos))
            {
                c.transform.position = pos;
            }
            else
            {
                SnapBackToOrigin(c);
            }
        }
    }

    int GetNearestFoundationIndex(Vector3 world, float maxDist)
    {
        int best = -1; float bestD = maxDist;
        for (int i = 0; i < layout.foundations.Count; i++)
        {
            float d = Vector2.Distance(world, ToWorld(layout.foundations[i]));
            if (d < bestD) { bestD = d; best = i; }
        }
        return best;
    }

    int GetNearestTableauColumn(Vector3 world, float maxDist)
    {
        int best = -1; float bestD = maxDist;
        for (int i = 0; i < layout.tableau.Count; i++)
        {
            float d = Vector2.Distance(world, ToWorld(layout.tableau[i]));
            if (d < bestD) { bestD = d; best = i; }
        }
        return best;
    }

    int SuitToFoundationIndex(char s) => s switch { 'C' => 0, 'D' => 1, 'H' => 2, 'S' => 3, _ => 0 };

    void RemoveFromAllContainers(SolitaireCard c)
    {
        foreach (var col in tableau) col.Remove(c);
        foreach (var f in foundations) f.Remove(c);
        waste.Remove(c);
        stock.Remove(c);
    }

    void FlipLastOfEachColumnIfNeeded()
    {
        for (int col = 0; col < tableau.Count; col++)
            if (tableau[col].Count > 0)
                tableau[col][tableau[col].Count - 1].faceUp = true;
    }

    void UpdateProgressUI()
    {
        int totalFoundationCards = 0;
        foreach (var f in foundations) totalFoundationCards += f.Count;
        float pct = Mathf.Clamp01(totalFoundationCards / 52f);
        if (progressBarFill) progressBarFill.fillAmount = pct;

        if (totalFoundationCards == 52)
        {
            AudioManager.instance.PlaySoundFXClip(winSound, transform, 1f);
            SwirlReshuffleAndRedeal();
        }
    }

    void SwirlReshuffleAndRedeal()
    {
        AudioManager.instance.PlaySoundFXClip(shuffleSound, transform, 1f);

        var all = new List<SolitaireCard>();
        void Collect(List<SolitaireCard> list) { all.AddRange(list); list.Clear(); }
        foreach (var col in tableau) Collect(col);
        foreach (var f in foundations) Collect(f);
        Collect(waste); Collect(stock);

        
        foreach (var c in all)
        {
            Vector3 p = c.transform.position;
            p.y += Random.Range(1.5f, 3f);
            p.x += Random.Range(-1.2f, 1.2f);
            c.transform.position = p;
            c.faceUp = false;
        }

        
        SolitaireDeck.Shuffle(ref all);

        
        int dealIndex = 0;
        for (int col = 0; col < 7; col++)
        {
            for (int depth = 0; depth <= col; depth++)
            {
                var card = all[dealIndex++];
                card.faceUp = false; 
                tableau[col].Add(card);
                PlaceInTableau(card, col, depth);
                if (depth == col) card.faceUp = true; 
            }
        }

        while (dealIndex < all.Count) stock.Add(all[dealIndex++]);
        LayoutStockAndWaste();
        UpdateProgressUI();
    }

    
    public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    public List<SolitaireCard> BuildDragGroup(SolitaireCard start)
    {
        var group = new List<SolitaireCard>() { start };

        int col = ColumnIndexOf(start);
        if (col >= 0)
        {
            int idx = tableau[col].IndexOf(start);
            for (int i = idx + 1; i < tableau[col].Count; i++)
            {
                var c = tableau[col][i];
                if (!c.faceUp) break; 
                group.Add(c);
            }
        }
        return group;
    }

    public bool IsTopOfStock(SolitaireCard c)
    {
        return stock.Count > 0 && stock[stock.Count - 1] == c;
    }

    public void StockClicked()
    {
        if (stock.Count > 0)
        {
            DrawFromStock(1);  
        }
        else
        {
            RedealWasteToStock();
        }
    }

    public void DrawFromStock(int n)
    {
        for (int k = 0; k < n && stock.Count > 0; k++)
        {
            var c = stock[stock.Count - 1];
            stock.RemoveAt(stock.Count - 1);
            c.faceUp = true;
            waste.Add(c);
        }
        LayoutStockAndWaste();
    }

    void RedealWasteToStock()
    {
        if (waste.Count == 0) return;

        for (int i = waste.Count - 1; i >= 0; i--)
        {
            var c = waste[i];
            waste.RemoveAt(i);
            c.faceUp = false;
            stock.Add(c);
        }
        LayoutStockAndWaste();
    }

}
