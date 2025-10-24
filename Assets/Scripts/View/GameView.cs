using UnityEngine;

public class GameView : MonoBehaviour
{
    GameInfoWidget gameInfoWidget;
    void Start()
    {
        var model = FindFirstObjectByType<GameModelProxy>().model;
        model.dataChanged += Model_dataChanged;

        gameInfoWidget = GetComponentInChildren<GameInfoWidget>();
    }

    private void Model_dataChanged(GameData data)
    {
        if (data.isGameOver)
        {
            gameInfoWidget.ShowGameOver(data.winner);
        }
        else
        {
            gameInfoWidget.ShowCurrentPlayer(data.currentPlayer);
        }
        GetComponentInChildren<BoardView>().SetData(data.boardData);
    }
}
