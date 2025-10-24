using UnityEngine;
using UnityEngine.UI;

public class FieldController : MonoBehaviour
{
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
    public void SetGridPosition(int rowIdx, int colIdx)
    {
        x = rowIdx;
        y = colIdx;
    }
}
