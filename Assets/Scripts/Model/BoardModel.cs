internal class BoardModel
{
    Symbol[,] fields;

    internal void Reset()
    {
        fields = new Symbol[3, 3];
    }

    internal bool TryPlace(Symbol s, int posX, int posY)
    {
        return true;
    }
}