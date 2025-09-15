using System;
using UnityEngine;

public class CellView : MonoBehaviour
{
    public int X { get; private set; }
    public int Y { get; private set; }
    
    [SerializeField] private SpriteRenderer _sprite;
    [SerializeField] private Color _defaultColor = Color.white;
    [SerializeField] private Color _validColor = Color.green;
    [SerializeField] private Color _invalidColor = Color.red;
    
    public void Init(int x, int y)
    {
        X = x;
        Y = y;
    }
    
    public void DefaultColor()
    {
        Debug.LogError("DefaultColor");

        _sprite.color = _defaultColor;
    }
    
    public void Highlight()
    {
        Debug.LogError("Highlight");
        _sprite.color = _validColor;
    }
    
    
    public void InvalidColor()
    {
        Debug.LogError("InvalidColor");

        _sprite.color = _invalidColor;
    }
}
