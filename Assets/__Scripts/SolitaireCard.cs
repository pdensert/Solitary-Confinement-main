// File: SolitaireCard.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SolitaireCard : MonoBehaviour
{
    private const float CARD_W = 2.56f;
    private const float CARD_H = 3.56f;

    
    [SerializeField] private AudioClip flipSound;

    private AudioSource audioSource;

    public char suit;         
    public int rank;          
    public bool faceUp { get; set; } = true;

    public GameObject back;      
    public JsonCard def;       

    Color tint = Color.black;
    string colS = "Black";
    Transform frontRoot;        
    SpriteRenderer srFront;          
    Camera cam;

    readonly List<GameObject> decos = new();  
    readonly List<GameObject> pips = new();  
    SpriteRenderer[] cachedSRs;               

    void Awake() => cam = Camera.main;

    public void Init(char eSuit, int eRank, bool startFaceUp = true)
    {
        suit = eSuit;
        rank = eRank;
        name = $"{suit}{rank}";

        if (suit is 'D' or 'H') { tint = Color.red; colS = "Red"; }

        def = SolitaireJsonDeck.GET_CARD_DEF(rank);   

        BuildFront();
        BuildDecorators();
        BuildPips();
        BuildFaceArt();
        BuildBack();

        SetFace(startFaceUp);
    }

    Vector3 FromJson(Vector3 v) =>       
        new(v.x * (CARD_W * 0.5f), v.y * (CARD_H * 0.5f), 0f);

    void EnsureFrontRoot()
    {
        if (frontRoot) return;
        var go = new GameObject("FrontRoot");
        go.transform.SetParent(transform, false);
        frontRoot = go.transform;
    }

    void BuildFront()
    {
        EnsureFrontRoot();
        var go = Instantiate(SolitaireDeck.SPRITE_PREFAB, frontRoot);
        srFront = go.GetComponent<SpriteRenderer>();
        srFront.sprite = SolitaireSpritesSO.FRONT;
        srFront.sortingOrder = 0;
        go.name = "front";

        var sz = srFront.sprite.bounds.size;
        frontRoot.localScale = new Vector3(CARD_W / sz.x, CARD_H / sz.y, 1f);
    }

    void BuildBack()
    {
        var go = Instantiate(SolitaireDeck.SPRITE_PREFAB, transform);
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = SolitaireSpritesSO.BACK;
        sr.sortingOrder = srFront.sortingOrder + 2;     
        go.name = "back";
        back = go;
    }

    void BuildDecorators()
    {
        foreach (var d in SolitaireJsonDeck.DECORATORS)
        {
            var go = Instantiate(SolitaireDeck.SPRITE_PREFAB, frontRoot);
            var sr = go.GetComponent<SpriteRenderer>();

            sr.sprite = d.type == "suit"
                ? SolitaireSpritesSO.SUITS[suit]
                : SolitaireSpritesSO.RANKS[rank];

            if (d.type == "rank") sr.color = tint;      
            sr.sortingOrder = srFront.sortingOrder + 1; 

            go.transform.localPosition = FromJson(d.loc);
            if (d.flip) go.transform.localRotation = Quaternion.Euler(0, 0, 180);
            if (d.scale != 1) go.transform.localScale = Vector3.one * d.scale;

            go.name = d.type;
            decos.Add(go);
        }
    }

    void BuildPips()
    {
        int i = 0;
        foreach (var p in def.pips)
        {
            var go = Instantiate(SolitaireDeck.SPRITE_PREFAB, frontRoot);
            var sr = go.GetComponent<SpriteRenderer>();

            sr.sprite = SolitaireSpritesSO.SUITS[suit];
            sr.color = tint;
            sr.sortingOrder = srFront.sortingOrder + 1; // ★ above front ★

            go.transform.localPosition = FromJson(p.loc);
            if (p.flip) go.transform.localRotation = Quaternion.Euler(0, 0, 180);
            if (p.scale != 1) go.transform.localScale = Vector3.one * p.scale;

            go.name = $"pip_{i++}";
            pips.Add(go);
        }
    }

   
    void BuildFaceArt()
    {
        if (string.IsNullOrEmpty(def.face)) return;
        var spr = SolitaireSpritesSO.GET_FACE(def.face + suit);
        if (!spr) { Debug.LogWarning($"Face sprite '{def.face}{suit}' missing"); return; }

        var go = Instantiate(SolitaireDeck.SPRITE_PREFAB, frontRoot);
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = spr;
        sr.sortingOrder = srFront.sortingOrder + 1;     
        go.name = def.face + suit;
    }

   
    void SetFace(bool up)
    {
        faceUp = up;
        if (back) back.SetActive(!faceUp);

        AudioManager.instance.PlaySoundFXClip(flipSound, transform, 1f);
    }

    public void ToggleFace() => SetFace(!faceUp);

    
    void CacheRenderers()
    {
        if (cachedSRs == null)
            cachedSRs = GetComponentsInChildren<SpriteRenderer>(true);
    }

    public void SetSpriteSortingLayer(string layer)
    {
        CacheRenderers();
        foreach (var sr in cachedSRs) sr.sortingLayerName = layer;
    }

    public void SetSortingOrder(int baseOrder)
    {
        CacheRenderers();
        foreach (var sr in cachedSRs)
        {
            if (sr.gameObject.name == "back") sr.sortingOrder = baseOrder + 2;
            else if (sr == srFront) sr.sortingOrder = baseOrder;
            else sr.sortingOrder = baseOrder + 1;
        }
    }

    public bool IsRed => suit is 'D' or 'H';
    public bool IsBlack => !IsRed;

    public bool CanStackOnTableau(SolitaireCard top)
    {
        if (top == null) return rank == 13;                    
        bool altColour = (IsRed && top.IsBlack) || (IsBlack && top.IsRed);
        return altColour && (rank == top.rank - 1);            
    }

    public bool CanPlaceOnFoundation(SolitaireCard top)
    {
        if (top == null) return rank == 1;                     
        return suit == top.suit && rank == top.rank + 1;
    }


    bool _dragging = false;
    Vector3 _lastMouseWorld;

    List<SolitaireCard> _dragGroup;
    
    Dictionary<SolitaireCard, Vector3> _groupOffsets;
    
    Dictionary<SolitaireCard, Vector3> _groupOrigin;

    private Dictionary<SolitaireCard, Quaternion> _originalRotations;

    Vector3 MouseWorld()
    {
        var cam = Camera.main;
        var m = Input.mousePosition;
        m.z = -cam.transform.position.z;   
        return cam.ScreenToWorldPoint(m);
    }

    void OnMouseDown()
    {
        if (!faceUp) return; 
        if (SolitaireGame.Instance == null) return;

        _dragGroup = SolitaireGame.Instance.BuildDragGroup(this);
        if (_dragGroup == null || _dragGroup.Count == 0) return;

        _groupOffsets = new Dictionary<SolitaireCard, Vector3>(_dragGroup.Count);
        _groupOrigin = new Dictionary<SolitaireCard, Vector3>(_dragGroup.Count);
        _originalRotations = new Dictionary<SolitaireCard, Quaternion>(_dragGroup.Count);

        var lead = this;
        foreach (var c in _dragGroup)
        {
            _groupOffsets[c] = c.transform.position - lead.transform.position;
            _groupOrigin[c] = c.transform.position;
            _originalRotations[c] = c.transform.rotation; 
        }

        for (int i = 0; i < _dragGroup.Count; i++)
        {
            _dragGroup[i].SetSortingOrder(10000 + i * 2);
        }

        _dragging = true;
        _lastMouseWorld = MouseWorld();
    }

    void OnMouseDrag()
    {
        if (!_dragging || _dragGroup == null) return;

        var cur = MouseWorld();
        var delta = cur - _lastMouseWorld;
        _lastMouseWorld = cur;

        foreach (var c in _dragGroup)
        {
            c.transform.position += delta;
            c.transform.Rotate(0f, 0f, 360f * Time.deltaTime);
        }
    }

    void OnMouseUp()
    {
        if (!faceUp && SolitaireGame.Instance != null && SolitaireGame.Instance.IsTopOfStock(this))
        {
            SolitaireGame.Instance.StockClicked();
            return;
        }

        if (!_dragging) return;
        _dragging = false;

        if (SolitaireGame.Instance != null)
        {
            SolitaireGame.Instance.HandleDropGroup(_dragGroup, this, _groupOrigin);
        }

        foreach (var c in _dragGroup)
        {
            if (_originalRotations != null && _originalRotations.TryGetValue(c, out var rot))
            {
                StartCoroutine(ResetRotationSmooth(c, rot, 0.15f)); 
            }
        }

        
        _dragGroup = null;
        _groupOffsets = null;
        _groupOrigin = null;
        _originalRotations = null;
    }

    private IEnumerator ResetRotationSmooth(SolitaireCard card, Quaternion targetRot, float duration = 0.2f)
    {
        Quaternion startRot = card.transform.rotation;
        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            card.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
        card.transform.rotation = targetRot;
    }

}
