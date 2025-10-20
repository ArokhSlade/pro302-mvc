using System.Collections.Generic;

internal class BoardModel
{
    Dictionary<(int, int), Symbol> fields;

    internal void Reset()
    {
        fields = new();
    }

    internal bool TryPlace(Symbol s, int posX, int posY)
    {
        if (posX >= 3) return false;
        if (posY >= 3) return false;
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