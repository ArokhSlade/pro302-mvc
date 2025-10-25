using System;
using UnityEngine;


public class DropData
{
    public Vector2 Position;
    public Vector2 Velocity;
}
public class Drop
{    
    public Vector2 Position;
    public Vector2 Velocity;

    public DropData Data { get; }

    public void Update()
    {
        throw new NotImplementedException();
    }
}