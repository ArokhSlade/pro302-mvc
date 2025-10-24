using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class FieldController : MonoBehaviour
{    
    GameModel model;

    int x;
    int y;

    [Inject]
    public void Setup(GameModel model)
    {
        this.model = model;
        Debug.Log("Injected GameModel into FieldController.");
    }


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
