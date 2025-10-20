using UnityEngine;

public class DebugView : MonoBehaviour
{
    GameModel model;

    GameData lastData;

    private void Start()
    {
        model = FindFirstObjectByType<GameModelProxy>().model;
    }

    string GetDebugString()
    {
        string retVal = "";

        if (lastData.isGameOver)
        {
            retVal += "The game is over.\n";
            retVal += $"{lastData.winner} has won.\n";
        }
        else
        {
            retVal += $"current player: {lastData.currentPlayer}\n";
        }
        retVal += "Board:\n";
        foreach(var key in lastData.boardData.fields.Keys)
        {
            retVal += $"{key.Item1}/{key.Item2}: {lastData.boardData.fields[key]}\n";
        }

        return retVal;
    }

    void Update()
    {
        if (lastData 
            != model.Data)
        {
            lastData 
                = model.Data;
            Debug.Log(lastData);
            Debug.Log(GetDebugString());
        }
    }
}
