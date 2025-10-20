using System.Collections.Generic;

internal class Grid
{
    Symbol[] fields;
    const int SizeX = 3;
    const int SizeY = 3;

    int GetIndex(int x, int y) => x + y * SizeX;

    internal void Reset()
    {
        fields = new Symbol[SizeX * SizeY];
    }

    internal Symbol GetField(int x, int y)
    {
        var index = GetIndex(x, y);
        return fields[index];
    }

}

internal class BoardModel
{
    Symbol[,] fields;
    Dictionary<(int, int), Symbol> fields2;
    Symbol[] fields3;



    internal void Reset()
    {
        fields = new Symbol[3, 3];
        fields2 = new();
        fields3 = new Symbol[3 * 3];
    }

    internal bool TryPlace(Symbol s, int posX, int posY)
    {
        return true;
    }
}