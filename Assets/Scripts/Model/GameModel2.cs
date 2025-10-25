using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GameData2
{
    public PlayerData2 player;
    public List<DropData> drops;
}

public class GameModel2 : ITickable
{
    public GameData2 data
    {
        get
        {
            var retVal = new GameData2();
            retVal.player = player.Data;
            retVal.drops = new();
            foreach(var drop in drops)
            {
                retVal.drops.Add(drop.Data);
            }
        }
    }

    private Player player;
    private List<Drop> drops;

    public void Move(Vector2 direction)
    {
        player.Move(direction);
    }

    public void Drop()
    {
        CreateDrop(player.Position);
    }

    private void CreateDrop(Vector2 position)
    {
        var newDrop = new Drop();
        newDrop.Position = position;
        newDrop.Velocity = Random.insideUnitCircle;
    }

    public void Tick()
    {
        foreach (var drop in drops)
        {
            drop.Update();
        }
    }
}