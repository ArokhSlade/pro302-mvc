using System;
using UnityEngine;

internal class Player
{
    PlayerData2 

    public PlayerData2 Data
    {
        get
        {
            return new PlayerData2() { Position = Position };
        }
    }
    public Vector2 Position { get; internal set; }
    
    internal void Move(Vector2 direction)
    {
        throw new NotImplementedException();
    }
}