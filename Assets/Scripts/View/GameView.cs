using UnityEngine;

public class GameView : MonoBehaviour
{
    void Start()
    {
        var model = FindFirstObjectByType<GameModelProxy>().model;
        model.dataChanged += Model_dataChanged;
    }

    private void Model_dataChanged(GameData data)
    {
        GetComponentsInChildren<BoardView>().SetData(data.boardData);
    }
}
