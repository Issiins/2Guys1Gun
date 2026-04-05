using System;
using UnityEngine;


public class WorldBounds : MonoBehaviour
{ 
    private SpriteRenderer _renderer;
    private void Awake()
    {
        SetRenderer();
    }

    public void SetSize(Vector2 size)
    {
        if (_renderer is null) 
            SetRenderer();
        _renderer.transform.localScale = size;
    }

    public Bounds GetBounds() => _renderer.bounds;

    private void SetRenderer()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }
}