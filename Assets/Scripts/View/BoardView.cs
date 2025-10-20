using UnityEngine;

public class BoardView : MonoBehaviour
{
    GameModel gameModel;
    GameData lastData;

    void Start()
    {
        int index = 0;
        foreach(var row in GetComponentsInChildren<RowView>())
        {
            row.RowIndex = index;
            index++;
        }
    }

    public void SetData(BoardData data)
    {
        foreach (var row in GetComponentsInChildren<RowView>())
        {
            row.SetData(data);
        }
    }
}
