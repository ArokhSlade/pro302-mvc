using System; //Action
using System.Collections.Generic;

public class GameData
{
    public Symbol currentPlayer;
    public Dictionary<(int, int), Symbol> fields;

    public bool isGameOver = false;
    public Symbol? winner = null;
}

public class GameModel
{
    //-----------------------------
    // From View(s) to Model
    //-----------------------------
    public event Action<GameData> dataChanged;
    private GameData data;
    public GameData Data { get; }

    public void UpdateData()
    {
        // collect data
        dataChanged?.Invoke(data);
    }

    //-----------------------------
    // From Controller(s) to Model
    //-----------------------------
    BoardModel board;
    Symbol currentPlayer;

    public void Reset()
    {
        currentPlayer = Symbol.X;
        board.Reset();
    }

    public void Place(Symbol s, int posX, int posY)
    {
        if (currentPlayer != s)
        {
            return;
        }

        if (board.IsGameOver())
        {
            return;
        }

        if (board.TryPlace(s, posX, posY))
        {
            SwitchPlayer();
            //update Data
        }
    }

    private void SwitchPlayer()
    {
        switch(currentPlayer)
        {
            case Symbol.X:
                currentPlayer = Symbol.O;
                break;
            case Symbol.O:
                currentPlayer = Symbol.X;
                break;
            default:
                throw new Exception("fatal error: invalid Player");
        }
    }


}

