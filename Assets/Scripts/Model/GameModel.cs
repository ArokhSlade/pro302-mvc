using System; //Action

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
    // From View(s) to Model
    //-----------------------------
    BoardModel board;
    public void Reset()
    {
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


}

