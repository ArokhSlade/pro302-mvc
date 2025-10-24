using UnityEngine;
using Zenject;

public class GameView : MonoBehaviour
{
    [Inject]
    GameModel model;

    GameInfoWidget gameInfoWidget;

    void Start()
    {
        gameInfoWidget = GetComponentInChildren<GameInfoWidget>();
        model.dataChanged += Model_dataChanged;
    }

    void OnDestroy()
    {
        model.dataChanged -= Model_dataChanged;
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
