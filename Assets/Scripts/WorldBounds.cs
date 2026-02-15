using System;
using UnityEngine;


public class WorldBounds : MonoBehaviour
{ 
    private SpriteRenderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }

    public Bounds GetBounds() => _renderer.bounds;
}
