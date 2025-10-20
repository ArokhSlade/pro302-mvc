using System.Collections.Generic;

public class BoardData
{
    public int sizeX;
    public int sizeY;

    public Dictionary<(int, int), Symbol> fields;
}

internal class BoardModel
{
    public BoardData Data 
    { 
        get
        {
            return new BoardData()
            {
                sizeX = SizeX,
                sizeY = SizeY,
                fields = new Dictionary<(int, int), Symbol>(this.fields)
            };
        }
    }

    const int SizeX = 3;
    const int SizeY = 3;

    Dictionary<(int, int), Symbol> fields;

    internal Symbol? GetField(int x, int y)
    {
        if (fields.TryGetValue((x, y), out Symbol retVal))
        {
            return retVal;
        }
        return null;
    }

    internal Symbol? GetWinner()
    {
        //hard-coded 3 ... not great i know. because this code depends on SizeX=SizeY=3
        for (int x = 0; x < 3; x++)
        {
            if (GetField(x,0) != null
                && GetField(x, 0) == GetField(x, 1)
                && GetField(x, 1) == GetField(x, 2))
            {
                return GetField(x, 0);
            }

            if (GetField(0, x) != null
                && GetField(0, x) == GetField(1, x)
                && GetField(1, x ) == GetField(2, x))
            {
                return GetField(0, x);
            }

            if (GetField(0, 0) != null
                && GetField(0, 0) == GetField(1, 1)
                && GetField(1, 1) == GetField(2, 2))
            {
                return GetField(0, 0);
            }

            if (GetField(0, 2) != null
                && GetField(0, 2) == GetField(1, 1)
                && GetField(2, 0) == GetField(1, 1))
            {
                return GetField(0, 2);
            }
        }
        return null;
    }

    internal bool IsGameOver()
    {
        if (fields.Count == SizeX * SizeY)
        {
            return true;
        }

        if (GetWinner() != null) 
        {
            return true;
        }

        return false;
    }

    internal void Reset()
    {
        fields = new();
    }

    internal bool TryPlace(Symbol s, int posX, int posY)
    {
        if (posX >= SizeX) return false;
        if (posY >= SizeY) return false;
        if (posY < 0) return false;
        if (posY < 0) return false;

        var pos = (posX, posY);

        if(fields.ContainsKey(pos))
        {
            return false;
        }
        return true;
    }
}