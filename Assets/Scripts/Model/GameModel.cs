using System; //Action
using Unity.VisualScripting;

public class GameData
{
    public Symbol currentPlayer;
    public BoardData boardData;
    public bool isGameOver = false;
    public Symbol? winner = null;

    public override string ToString()
    {
        string retVal = "";

        retVal += $"current player: {currentPlayer}";
        
        return retVal;
    }
}

public interface IResettable
{
    void Reset();
}

public class GameModel : IResettable, IInitializable
{
    //-----------------------------
    // From View(s) to Model
    //-----------------------------
    public event Action<GameData> dataChanged;
    private GameData data;
    public GameData Data => data;

    public void UpdateData()
    {
        data = new GameData()
        {
            currentPlayer = currentPlayer,
            isGameOver = board.IsGameOver(),
            winner = board.GetWinner(),
            boardData = board.Data
        };

        dataChanged?.Invoke(data);
    }

    //-----------------------------
    // From Controller(s) to Model
    //-----------------------------
    BoardModel board = new BoardModel();
    Symbol currentPlayer;

    public void Reset()
    {
        currentPlayer = Symbol.X;
        board.Reset();

        UpdateData();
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
            UpdateData();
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

    public void Initialize()
    {
        Reset();
    }
}

