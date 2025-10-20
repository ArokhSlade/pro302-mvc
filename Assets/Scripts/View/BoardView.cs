using UnityEngine;

public class BoardView : MonoBehaviour
{
    GameModel gameModel;
    GameData lastData;

    void Start()
    {
        gameModel = FindFirstObjectByType<GameModelProxy>().model;

        int index = 0;
        foreach(var row in GetComponentsInChildren<RowView>())
        {
            row.RowIndex = index;
            index++;
        }
    }

    void SetData(BoardData data)
    {
        foreach (var row in GetComponentsInChildren<RowView>())
        {
            row.SetData(data);
        }
    }

    void Update()
    {
        if (lastData != gameModel.Data)
        {
            lastData = gameModel.Data;
            SetData(lastData.boardData);
        }
    }
}
