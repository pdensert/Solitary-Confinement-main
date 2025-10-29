// File: SolitaireLayoutConfig.cs
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LayoutPoint { public float x; public float y; public string layer = "Default"; }

[System.Serializable]
public class SolitaireLayout
{
    public Vector2 multiplier = new Vector2(1, 1);
    public List<LayoutPoint> tableau = new List<LayoutPoint>(); 
    public List<LayoutPoint> foundations = new List<LayoutPoint>(); 
    public LayoutPoint stock;
    public LayoutPoint waste;
    public float tableauVerticalOffset = -0.4f; 
}

public class SolitaireLayoutConfig : MonoBehaviour
{
    public static SolitaireLayoutConfig S { get; private set; }
    [Header("Inscribed")] public TextAsset jsonLayoutFile;
    [Header("Dynamic")] public SolitaireLayout layout;

    void Awake()
    {
        layout = JsonUtility.FromJson<SolitaireLayout>(jsonLayoutFile.text);
        S = this;
    }
}
