using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class FieldController : MonoBehaviour
{
    [Inject]
    GameModel model;

    int x;
    int y;

    void Start()
    {
        model = FindFirstObjectByType<GameModelProxy>().model;
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        var currentPlayer = model.Data.currentPlayer;
        model.Place(currentPlayer, x, y);
    }
    public void SetGridPositionInternal((int rowIdx, int colIdx) pos)
    {
        x = pos.rowIdx;
        y = pos.colIdx;
    }
}
